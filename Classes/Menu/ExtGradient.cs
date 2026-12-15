using System;
using System.Linq;
using externallol.Menu;
using UnityEngine;

namespace externallol.Classes
{
    public class ExtGradient
    {

        public GradientColorKey[] colors = GetSolidGradient(Color.magenta);
        public bool               copyRigColor;

        public Func<Color> customColor;

        public bool epileptic;
        public bool pastelRainbow;

        public bool rainbow;

        public bool transparent;

        // new Gradient() allocates a native object. It used to be created on EVERY colour lookup
        // (per menu object, per frame, plus 128x per gradient texture), so one instance is cached and
        // only rebuilt when the keys actually change.
        private Gradient         cachedGradient;
        private GradientColorKey[] cachedKeys;

        private int   cachedFrame = -1;
        private Color cachedColor;

        public static GradientColorKey[] GetSolidGradient(Color color) =>
                new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f), };

        public static GradientColorKey[] GetSimpleGradient(Color a, Color b) =>
                new[] { new GradientColorKey(a, 0f), new GradientColorKey(b, 0.5f), new GradientColorKey(a, 1f), };

        public Color GetColor(int index)
        {
            if (rainbow)
                return Color.HSVToRGB((Time.time + index / 8) % 1f, 1f, 1f);

            if (pastelRainbow)
                return Color.HSVToRGB(Time.time + index / 8, 0.3f, 1f);

            if (epileptic)
                return Main.RandomColor();

            if (copyRigColor)
                return PlayerGuard.HasLocalRig ? RigManager.GetPlayerColor(VRRig.LocalRig) : Color.white;

            if (transparent)
            {
                Color targetColor = colors[index].color;
                targetColor.a = 0f;

                return targetColor;
            }

            if (customColor != null)
                return customColor?.Invoke() ?? Color.magenta;

            return colors[index].color;
        }

        public void SetColor(int index, Color color, bool setMirror = true)
        {
            rainbow       = false;
            pastelRainbow = false;

            epileptic    = false;
            copyRigColor = false;

            customColor = null;
            cachedFrame = -1;

            if (colors.Length <= 2)
                colors = GetSimpleGradient(colors[0].color, colors[^1].color);

            if (setMirror && index == 0)
            {
                colors[0].color  = color;
                colors[^1].color = color;
            }
            else
                colors[index].color = color;
        }

        public void SetColors(Color color)
        {
            rainbow       = false;
            pastelRainbow = false;

            epileptic    = false;
            copyRigColor = false;

            customColor = null;
            cachedFrame = -1;

            for (int i = 0; i < colors.Length; i++)
                colors[i].color = color;
        }

        public Color GetColorTime(float time)
        {
            if (rainbow)
                return Color.HSVToRGB(time, 1f, 1f);

            if (pastelRainbow)
                return Color.HSVToRGB(time, 0.3f, 1f);

            if (epileptic)
                return Main.RandomColor();

            if (copyRigColor)
                return PlayerGuard.HasLocalRig ? RigManager.GetPlayerColor(VRRig.LocalRig) : Color.white;

            if (transparent)
            {
                Color targetColor = GetGradient().Evaluate(time);
                targetColor.a = 0f;

                return targetColor;
            }

            if (customColor != null)
                return customColor?.Invoke() ?? Color.magenta;

            return GetGradient().Evaluate(time);
        }

        private Gradient GetGradient()
        {
            cachedGradient ??= new Gradient();

            if (!KeysMatchCache())
            {
                cachedGradient.colorKeys = colors;

                if (cachedKeys == null || cachedKeys.Length != colors.Length)
                    cachedKeys = new GradientColorKey[colors.Length];

                for (int i = 0; i < colors.Length; i++)
                    cachedKeys[i] = colors[i];
            }

            return cachedGradient;
        }

        private bool KeysMatchCache()
        {
            if (cachedKeys == null || cachedKeys.Length != colors.Length)
                return false;

            for (int i = 0; i < colors.Length; i++)
            {
                if (cachedKeys[i].color != colors[i].color ||
                    cachedKeys[i].time  != colors[i].time)
                    return false;
            }

            return true;
        }

        public Color GetCurrentColor(float offset = 0f)
        {
            // Every menu object asking for the same animated colour in the same frame gets one result.
            // (Random/rig/custom colours are intentionally not cached.)
            bool cacheable = offset == 0f && !epileptic && !copyRigColor && customColor == null;

            if (cacheable && cachedFrame == Time.frameCount)
                return cachedColor;

            Color color = GetColorTime((offset + Time.time * Settings.gradientSpeed) % 1f);

            if (cacheable)
            {
                cachedFrame = Time.frameCount;
                cachedColor = color;
            }

            return color;
        }

        public bool IsFlat()
        {
            if (rainbow || pastelRainbow || epileptic || copyRigColor || colors.Length == 0)
                return false;

            Color first = colors[0].color;

            for (int i = 1; i < colors.Length; i++)
            {
                if (colors[i].color != first)
                    return false;
            }

            return true;
        }

        public ExtGradient Clone() =>
                new()
                {
                        rainbow       = rainbow,
                        pastelRainbow = pastelRainbow,
                        epileptic     = epileptic,
                        copyRigColor  = copyRigColor,
                        customColor   = customColor,
                        colors        = colors.Select(c => new GradientColorKey(c.color, c.time)).ToArray(),
                };
    }
}