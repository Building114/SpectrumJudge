using System;
using System.Collections.Generic;
using System.Globalization;
using SpectrumJudge.Core;
using UnityEngine;
using UnityEngine.UI;


namespace SpectrumJudge
{
    internal static partial class ProceduralMeterService
    {
        internal static void ReleaseHost(
            scrHitErrorMeter meter)
        {
            if (meter == null)
                return;

            try
            {
                int id = meter.GetInstanceID();
                Binding binding;
                if (!Bindings.TryGetValue(id, out binding) ||
                    binding == null)
                {
                    return;
                }

                RestoreIfOwned(
                    binding.StraightImage,
                    binding.AssignedStraight,
                    binding.OriginalStraight);
                RestoreIfOwned(
                    binding.CurvedImage,
                    binding.AssignedCurved,
                    binding.OriginalCurved);
                Bindings.Remove(id);
            }
            catch
            {
            }
        }

        internal static void RestoreOriginals()
        {
            foreach (Binding binding in Bindings.Values)
            {
                if (binding == null)
                    continue;

                try
                {
                    RestoreIfOwned(binding.StraightImage, binding.AssignedStraight, binding.OriginalStraight);
                    RestoreIfOwned(binding.CurvedImage, binding.AssignedCurved, binding.OriginalCurved);
                    binding.PendingVerify = false;
                }
                catch
                {
                }
            }
        }


        private static void Apply(scrHitErrorMeter meter)
        {
            try
            {
                EnsureGenerated();
                Binding binding = GetOrCreateBinding(meter);
                CaptureTargetsAndOriginals(binding);

                Sprite straight = ExpectedStraightSprite();
                Sprite curved = ExpectedCurvedSprite();
                bool assigned = false;

                if (binding.StraightImage != null && straight != null)
                {
                    binding.StraightImage.sprite = straight;
                    binding.AssignedStraight = straight;
                    assigned = true;
                }

                if (binding.CurvedImage != null && curved != null)
                {
                    binding.CurvedImage.sprite = curved;
                    binding.AssignedCurved = curved;
                    assigned = true;
                }

                if (!assigned)
                {
                    return;
                }

                binding.PendingVerify = true;
                binding.VerifyAtFrame = Time.frameCount + 1;
                binding.RemainingReapply = MaxReapplyCount;
            }
            catch (Exception ex)
            {
                Log("[SpectrumJudge][Meter] apply failed: " + ex);
            }
        }

        private static Binding GetOrCreateBinding(scrHitErrorMeter meter)
        {
            int id = meter.GetInstanceID();
            Binding binding;
            if (!Bindings.TryGetValue(id, out binding))
            {
                binding = new Binding { Meter = meter };
                Bindings[id] = binding;
            }
            return binding;
        }

        private static void CaptureTargetsAndOriginals(Binding binding)
        {
            if (binding == null || binding.Meter == null)
                return;

            if (binding.Meter.straightMeter != null)
            {
                Image image = binding.Meter.straightMeter.GetComponent<Image>();
                if (image != null)
                {
                    if (!ReferenceEquals(binding.StraightImage, image))

                    binding.StraightImage = image;
                    if (binding.OriginalStraight == null && !IsGeneratedSprite(image.sprite))
                        binding.OriginalStraight = image.sprite;
                }
            }

            if (binding.Meter.curvedMeter != null)
            {
                Image image = binding.Meter.curvedMeter.GetComponent<Image>();
                if (image != null)
                {
                    if (!ReferenceEquals(binding.CurvedImage, image))

                    binding.CurvedImage = image;
                    if (binding.OriginalCurved == null && !IsGeneratedSprite(image.sprite))
                        binding.OriginalCurved = image.sprite;
                }
            }
        }

        private static void EnsureGenerated()
        {
            bool regenerateStraight = _straight == null || _straight.Version != _version;
            bool regenerateCurved = _curved == null || _curved.Version != _version;
            if (!regenerateStraight && !regenerateCurved)
                return;

            _generationTime = Time.unscaledTime;

            if (regenerateStraight)
                ReplaceGenerated(ref _straight, GenerateStraight());

            if (regenerateCurved)
                ReplaceGenerated(ref _curved, GenerateCurved());
        }

        private static Sprite ExpectedStraightSprite()
        {
            EnsureGenerated();
            if (ShapeMode == MeterShapeMode.Curved)
                return _curved != null ? _curved.Sprite : null;
            return _straight != null ? _straight.Sprite : null;
        }

        private static Sprite ExpectedCurvedSprite()
        {
            EnsureGenerated();
            if (ShapeMode == MeterShapeMode.Straight)
                return _straight != null ? _straight.Sprite : null;
            return _curved != null ? _curved.Sprite : null;
        }

        private static bool IsGeneratedSprite(Sprite sprite)
        {
            if (sprite == null)
                return false;

            return
                (_straight != null && ReferenceEquals(sprite, _straight.Sprite)) ||
                (_curved != null && ReferenceEquals(sprite, _curved.Sprite));
        }

        private static void RestoreIfOwned(Image image, Sprite expected, Sprite original)
        {
            if (image == null || original == null)
                return;

            if (expected != null && !ReferenceEquals(image.sprite, expected))
                return;

            image.sprite = original;
        }

        private static string DescribeImage(Image image)
        {
            if (image == null)
                return "<none>";

            Sprite sprite = image.sprite;
            if (sprite == null)
                return image.gameObject.name + "/sprite=<null>";

            string texture =
                sprite.texture == null
                    ? "<no texture>"
                    : sprite.texture.width + "x" + sprite.texture.height;

            return image.gameObject.name + "/" + sprite.name + "/" + texture;
        }

        private static void ReplaceGenerated(ref GeneratedMeter slot, GeneratedMeter replacement)
        {
            GeneratedMeter old = slot;
            slot = replacement;

            if (old != null)
            {
                if (old.Sprite != null)
                    UnityEngine.Object.Destroy(old.Sprite);
                if (old.Texture != null)
                    UnityEngine.Object.Destroy(old.Texture);
            }
        }

    }
}
