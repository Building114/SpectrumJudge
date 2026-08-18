using System;
using System.Collections.Generic;
using System.Globalization;

namespace SpectrumJudge.Core
{
    public static class Builtin121Preset
    {
        public const string ProfileId = "builtin-121-zh-v3";
        public const string ProfileName = "121级中文";

        private static readonly string[] Texts =
        {
            "太快了！！","抢太狠了！！","飞出去了！","抢爆了！","这也太早了！","急过头了！","早太多了！","太早了！","很明显早了！","早了一大截！","早得有点离谱！","早多了！","明显早！","很早！","偏早！",
            "早了！","稍快！","有点快！","快了一点！","再慢一点！","早一点！","略早！","稍早！","微早！","有点早！","已经很近了！","挺准！","很准！","更近了！","接近完美！",
            "完美边缘！","准！","很稳！","真准！","精准！","更精准！","相当准！","超准！","极准！","稳！","稳住了！","很接近！","很近！","更近！","贴近中心！",
            "靠近中心！","快贴上了！","贴住了！","精确！","很精确！","超精确！","只差一点！","神准！","太稳了！","离谱准！","太准了！","快正中了！","几乎正中！","贴着正中！","擦到中心！",
            "正中！！",
            "擦到中心！","贴着正中！","几乎正中！","快正中了！","太准了！","离谱准！","太稳了！","神准！","只差一点！","超精确！","很精确！","精确！","贴住了！","快贴上了！","靠近中心！",
            "贴近中心！","更近！","很近！","很接近！","稳住了！","稳！","极准！","超准！","相当准！","更精准！","精准！","真准！","很稳！","准！","完美边缘！",
            "接近完美！","更近了！","很准！","挺准！","已经很近了！","有点晚！","微晚！","稍晚！","略晚！","晚一点！","再快一点！","慢了一点！","有点慢！","稍慢！","晚了！",
            "偏晚！","很晚！","明显晚！","晚多了！","晚得有点离谱！","晚了一大截！","很明显晚了！","太晚了！","晚太多了！","拖过头了！","这也太晚了！","拖爆了！","慢出去了！","拖太狠了！！","太慢了！！"
        };

        private struct Anchor
        {
            public double Angle;
            public int R;
            public int G;
            public int B;

            public Anchor(double angle, string hex)
            {
                Angle = angle;
                R = int.Parse(hex.Substring(1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                G = int.Parse(hex.Substring(3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                B = int.Parse(hex.Substring(5, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            }
        }

        private static readonly Anchor[] Anchors =
        {
            new Anchor(0,  "#F4FFFF"),
            new Anchor(15, "#4DBEFF"),
            new Anchor(30, "#55D878"),
            new Anchor(45, "#FFD84A"),
            new Anchor(60, "#FF0000")
        };

        public static SpectrumProfile CreateProfile()
        {
            if (Texts.Length != 121)
                throw new InvalidOperationException("Built-in 121 text table must contain exactly 121 entries.");

            var profile = new SpectrumProfile
            {
                SchemaVersion = ProfileCodec.CurrentSchemaVersion,
                ProfileId = ProfileId,
                Name = ProfileName,
                Rules = new List<ProfileRule>(121)
            };

            for (int angle = -60; angle <= 60; angle++)
            {
                bool center = angle == 0;
                double min;
                double max;
                bool includeMin;
                bool includeMax;

                if (angle < 0)
                {
                    min = angle;
                    max = angle + 1;
                    includeMin = true;
                    includeMax = false;
                }
                else if (angle > 0)
                {
                    min = angle - 1;
                    max = angle;
                    includeMin = false;
                    includeMax = true;
                }
                else
                {
                    min = 0;
                    max = 0;
                    includeMin = true;
                    includeMax = true;
                }

                string id = center
                    ? "builtin-121-center"
                    : angle < 0
                        ? "builtin-121-neg-" + Math.Abs(angle).ToString("00", CultureInfo.InvariantCulture)
                        : "builtin-121-pos-" + angle.ToString("00", CultureInfo.InvariantCulture);

                profile.Rules.Add(new ProfileRule
                {
                    Id = id,
                    Name = angle.ToString("+0;-0;0", CultureInfo.InvariantCulture) + "°",
                    Enabled = true,
                    Priority = center ? 100 : 0,
                    Unit = TimingUnitCodec.AngleToken,
                    Minimum = min,
                    Maximum = max,
                    IncludeMinimum = includeMin,
                    IncludeMaximum = includeMax,
                    MatchRoundingEnabled = false,
                    MatchRoundingDigits = 0,
                    MatchRoundingMode = "AwayFromZero",
                    TextSet = true,
                    Text = Texts[angle + 60],
                    ColorSet = true,
                    Color = ColorForAngle(angle)
                });
            }

            ProfileCodec.ValidateProfile(profile);
            return profile;
        }

        public static string ColorForAngle(double angle)
        {
            double a = Math.Abs(angle);
            if (a <= Anchors[0].Angle)
                return ToHex(Anchors[0].R, Anchors[0].G, Anchors[0].B);
            if (a >= Anchors[Anchors.Length - 1].Angle)
            {
                Anchor last = Anchors[Anchors.Length - 1];
                return ToHex(last.R, last.G, last.B);
            }

            for (int i = 0; i < Anchors.Length - 1; i++)
            {
                Anchor left = Anchors[i];
                Anchor right = Anchors[i + 1];
                if (a < left.Angle || a > right.Angle)
                    continue;

                double t = (a - left.Angle) / (right.Angle - left.Angle);
                int r = LerpByte(left.R, right.R, t);
                int g = LerpByte(left.G, right.G, t);
                int b = LerpByte(left.B, right.B, t);
                return ToHex(r, g, b);
            }

            throw new InvalidOperationException("Color anchor interpolation failed.");
        }

        private static int LerpByte(int a, int b, double t)
        {
            return (int)Math.Round(a + ((b - a) * t), MidpointRounding.AwayFromZero);
        }

        private static string ToHex(int r, int g, int b)
        {
            return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", r, g, b);
        }
    }
}
