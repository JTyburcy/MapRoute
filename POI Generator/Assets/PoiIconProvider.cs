using MapRoute.POI_Generator.Models;
using Mapsui.Styles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.POI_Generator.Assets
{
    internal class PoiIconProvider : IPoiIconProvider
    {
        public ImageStyle CreateIcon(PoiType type)
        {
            (string source, Color? fillColor) = type switch
            {
                PoiType.CbXE => (PoiIcons.CbXE, Color.Peru),
                PoiType.CbXF => (PoiIcons.CbXF, Color.Red),
                PoiType.CbXG => (PoiIcons.CbXG, Color.DarkOrange),
                PoiType.CbXQ => (PoiIcons.CbXQ, Color.PaleVioletRed),
                PoiType.CbXR => (PoiIcons.CbXR, Color.DarkOrange),
                PoiType.CbXT => (PoiIcons.CbXT, default),
                PoiType.CbXW => (PoiIcons.CbXW, default),
                PoiType.CbXX => (PoiIcons.CbXX, default),
                PoiType.CbXZ => (PoiIcons.CbXZ, Color.LightSkyBlue),
                _ => (PoiIcons.CbXZ, Color.LightSkyBlue),
            };

            return new ImageStyle
            {
                RelativeOffset = new RelativeOffset(0.0, 0.5),
                SymbolScale = 0.65f,
                Image = new Image
                {
                    Source = source,
                    SvgFillColor = fillColor,
                    SvgStrokeColor = Color.DimGray,
                }
            };
        }
    }

    internal static class PoiIcons
    {
        private const string defalutIcon = "embedded://Mapsui.Resources.Images.pin.svg";

        public const string CbXE = "base64-content://iVBORw0KGgoAAAANSUhEUgAAAFAAAABQCAYAAACOEfKtAAAACXBIWXMAAAsTAAALEwEAmpwYAAAEuklEQVR4nO2bzY8URRiHH3GDrh+AQSABlQO6xpNeTIxAdA9+RE8Qid" +
            "50/bpoCAcUOSoY9UKiJEb9D8yyrlGMohCNqwcRxAQVFzVGA4YQFXYX1Bh1zKu/Siqd7tnpmZ2equl6kkq2q6e3fu/bVW9Vvd0NiUQikUhEwCXACPA68DVwBvgN+AEYBx4EFvZaZIgMAluB00BjlnIKeBwY6LXoUFgOfOo5aI962tXA" +
            "hXLuKuBenftHv/sIWErNWQ78KIfYkF3TwjWrgUld8xVwKTVl0Ot57wOLVG+9ahtwSDFwIufaBcCHunYfMI8aslUOOOI57y5gOhPzzFEUOPGofvMwNZxtT8v4NZ7zXHyzGfcmxcBmrC2YaA6rJy/V37PV++eiYMSbMJBw1/MeK/m/3m" +
            "7ixMMl6qNy4rgEP6DjbV7P8/m4IAY2o9Ve5zvLPxeFEycl1pYqxuc6tmHrM9EkBjbDOSTrjKL6PCcGzbSEXpw5vqjN/5fXU12vo8V6d8710Fo5cKLNnhqtAyczQ/iQjm+egxjYLlEN4XEJtS2b8ZSOLYnQjZ41G9FNIiMS+66OlwBT" +
            "qtsyR8uYdkoUznML6VMSbYthYz3wt+reAIZbiIlr6+g8xxNeEsFt5dblpLSKYqDlBb+p61bOOB/YLwd8oF6JsitPAgeBmYIYuFDpLLt2b12TCdl01mTOQrpo2Lokwpd1Tmf5TvzEG7LvaUheoxh4AXCVJp69mSyNTT4J/h/OW7yJpV" +
            "n5VQmHlNLPYZFS968pTzijh0rfA2PA/d7uJZFIJBKJ/xjQBGFP6c7O4fasqJzVIv6+fpjNFwMHKnBaUTkgDVFyHvCZDLHdxYaKjFmsto56TpxPhGzytnG92JIt8Zy4kcg4F/hO4q039IoN0vCtNEXDPYEIn+f1wruJiIMS/VCvhSh5" +
            "0dDj1XOIgFsl+IQSCSFMZj9J0y1EwL42n39UkSG3lFnQXC+hU14qPwQWeOm0GwiYXRL5LOHxnLSNEiirgL+AP5SJDo1lwO96OmhZ8OB4RXf4ZcIlGI22tnsU+AL409t72t0dIlyGvOfTDWk3Gx6per36UsHmfRfh4+J0trxYlYDr1O" +
            "AMcEfkKSPTfqdsMZuuraLR7WpsB/3DDtlktnWdPWpsHf3Detn0ThWNncyJH2e0TMi+8xfq8TJpztphtnWVKwoC8PaCd/5CPnahKFvMxkq43XubwL08FBP2EtPPsuG2XgjYr8Y3Ey+bZYO9v1Mp7uXHX/RdXKwMyoaGPnSsjBfU6M6c" +
            "c5dpwz6tMtajvWerOnbKluerFOceVQ7niHZ31C9WtyLz27l+hNmujmGds+fWleFe1V2ZqR9V/ZsSamW36l6t0IFldKxUveULK8NtyAcy9e6jGv8uX646c3pVlNEx4CVCKiPvruN9zmBDqJcOLKujyJ6uUdTgmOp3S7yVtwoywd0cwm" +
            "V0NLOnaxQ1OOQtTrPB+8oKHVhGRzN7ukazBlcoUE+pjBaI7jZldATlwBhJDuyQ5MAOSQ7skOTADkkO7CcHNgIvZe3pCsmBHRKUmBg1ByUmRs3H1eCNmfrVqj9GeASl+ZlZ4szThEdQmudL0PGMiGMSEuKHLTFqTiQSiQR9zL/eJjI5" +
            "ghbKCAAAAABJRU5ErkJggg==";

        public const string CbXF = "base64-content://iVBORw0KGgoAAAANSUhEUgAAAEIAAABCCAYAAADjVADoAAAACXBIWXMAAAsTAAALEwEAmpwYAAADo0lEQVR4nO2bSWgUQRRAKyoxuB0juN304EEvMa44GLsqjcSIS0/9JoF" +
            "cjF4C3gRPzfzfCagoiBFEDyq4EcRcDCgaVBBBwYMHQRCiHqPiEqOgkkRqlpDMTHcymaW7h3rwTynqT7+q6tTWjGk0Go1GExiG5awxAFsFUKeQeKSkAdSZrFvSahZWjLi7RQA+FYDjAmiivIHjQtITYbuNLEyIVGv9K7+AnFA5O1kY4" +
            "La7l0saC0BCMlRuw8Y9gUqIdTh1XOKHoCRMGSpDpnluYWAihO0ezGkhoJdq7MZizoJS51N1GuA2cIkvcvO6+1lQCIm9038MjjRB9/Jy5+XtTj2X9COrAc6XO68nXFL/tJaROMgqhAB6lJX7bqVy5yAkDWS9uPpZYI1AAywohBaRQot" +
            "Io0Wk0SKKFGGAs4LbdFRIusAl3uFA1zhgotlObHUcZ17Vi2iy3JUC6IrflJwDvlHT9qoVweOJ7ULScAHT5jOW1Te/qkSY0L1BAP3M3wPoj6cMSWerRoRlObUc6J33UKDjQuIXr783S3dfVYgQMtHl8z4YMducZQLolI+ot/mGSOREc" +
            "MBX3l0fL6oyho1r/Xa2eJx2RloEb3fqfbfuJG2bLCvpuU+5nkiLMOOJTT7D4hNjEzWZshzwhE/PuRlpESKe2OXzL/LZ1LLNEg94SpN4L9IiTKt7vc9L8Ndu2bMuVXKihgPe9hkalyMtItbh1HnNH1KB3wXQLd8XavIhE12RFqEQgH2" +
            "+DzlDJKfjeQ50IifCALehqEMfiVfz5Y6cCIWaL8xNAg2rhRqrFhGW5dSqjd0Ce8KoYdMOr9yRFDG55pB4aTbDJLk2ieNG5kNkRWTgkNicegj8nftixNeGxGNKGpuByIvI0NLiLFKtLoBMtVehdq1YAVSNiGLRItJoEWm0iDRaRBREC" +
            "En3K5Yb8EGYRXzm7acXlztvzHKW5Gz4hkoEJJfWfa2tJ5eWK6fa7FWnY3nWJWETQcl1gtqD5IAPSxpqX1PiqMcCLYQiIIDQIkiLENUigksa44CPVRR9dTm6InBc3dPM1MUBD0VWBM+e3RUmYiinPqD3RfSuis1qc1A3Xub+w/Hr1Gv" +
            "Dya1/Sd/m3iOwl4XpCrIoRAbgdXVTVwUHulFMXeqkLDARsdQBzseixnYJQg2pQC+lK/RnCmH4cEXiX8PGwyxMCNttLMl8YNafMuGgOkVjYcVsc1ap4aJaqtQft6k6Vd1ep18ajUaj0bCK8B+iaPXJ6zPeFgAAAABJRU5ErkJggg==";

        public const string CbXG = "base64-content://iVBORw0KGgoAAAANSUhEUgAAADIAAAAyCAYAAAAeP4ixAAAACXBIWXMAAAsTAAALEwEAmpwYAAADdUlEQVR4nO2ZW2sTQRTHJ9R6QRREsaht0plEG7PnpEhU+mQF9UUUEayCgk" +
            "W8fAOLH0AQXwR98vYFLBRb1Ja2yZwkba1IRat4Q0EUfNHaolQRFSOTrrZiLjubTLpg/zBv2bP7y5w5cy6MzWlOsyeRhL2ccEQQ/OASHtUncEs57IYIa4WEYSEhzUwqNhKr5oQXBWHmryVhYm28cU0ptgNJa70gfG3bG2am1DDYsIRL6" +
            "P4Hwl6c8JZb2zxpbeIS3k3ZgjvrKLaCmVBd34bVnPBxPojfK5iIHta1LRKwUxB8tiG6am83LTICweNQIwieF4OYcgkc96fCqxxDSGzlEr7bz19tpuZ5RiAi7ZH5nHDIEcSfBV0OIdqExJ/2M6dZhvmMQCgJglN6EPZ5kXCI5VOG+YSE" +
            "c27siryeAAOFQSS8cgVCOKZcsoIg6cIgBJNujXPCjsK28WTFXItLfFHKPxWU1oFC9lWU4xK+GT/snLCjtG2HZw7D76TR8BuUeKJE3/3i5D0BwiZ1rmyXHPQP4LKygoje6EqVT5UA4jjVCBCEp1MUvMvKLU4Qdw+CrTrvUvkaJ7hnBCQ" +
            "ocY9LkAesvaWKeUYZ5hOEo9rhNwk7mNdUn4D9mi51g3lSmextnHa8G9I6yryqYKLRmnF5FduR8VDCCjKvihOc1XCv+zW90cXMiwp1hxaoD3TsYgRx9QzzokLxSGS6onNyXvC6sRyqVNUTHte84S8bzW5LUc5uSkE3w/PMi4qNxKoFYV" +
            "Ibxos7w+NQwwlfarrZFW+lLrZEf8TPJb7R2xnoDFBgIfOaBEVBEH7QzMd6c94z7S1VguCIasly1SqS+LRYpVlW8XjjZi7xkybM6MwMQEjcprLmPL+9WWpb1jkM4XZO+FXvzOC4ys3UhzoIFmMigQcrAqPqF20YzcUJOnU6mu5hyNrqw" +
            "s30loQJ1VMwDiMINnIJ743CULar2RNMWXXGU39B8NY0jJAwoYKNURh/Ksq1L01XMFj+hkXOtpJGhekuAOBHVgnZI4pLBkGGWCXFCY/p1DPCMYi1i1Va2cGnRqUpikYuvMBmuWw+47ihQfkgoMcTFagdolPuIhU8DHWHljLPKMN8nHCf" +
            "lrtJfJJ3KuYJoGR0t5DYN2Pam8mxE2ljs/hyK9wfXm5nxdfUwCg7DFIzTYltqsye7e+b03+rX5/PXff5Jrk1AAAAAElFTkSuQmCC";

        public const string CbXQ = defalutIcon;
        public const string CbXR = defalutIcon;
        public const string CbXT = defalutIcon;
        public const string CbXW = defalutIcon;
        public const string CbXZ = defalutIcon;
        public const string CbXX = defalutIcon;
    }
}
