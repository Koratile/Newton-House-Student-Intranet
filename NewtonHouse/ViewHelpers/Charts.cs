using System.Globalization;
using System.Net;
using System.Text;

namespace NewtonHouse.ViewHelpers
{
    public class ChartSeries
    {
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public double[] Values { get; set; } = System.Array.Empty<double>();
    }

    public static class Charts
    {
        private static string N(double d) => d.ToString("0.##", CultureInfo.InvariantCulture);

        private static string E(string? text) => WebUtility.HtmlEncode(text ?? string.Empty);

        private static string SafeColor(string? color) => System.Text.RegularExpressions.Regex.IsMatch(color ?? string.Empty, "^#[0-9a-fA-F]{3,8}$") ? color! : "#00a8b9";

        public static string Donut(double present, double absent, double late, string centreBig, string centreSmall)
        {
            double total = present + absent + late;
            if (total <= 0) total = 1;

            double r = 54, cx = 75, cy = 75;
            double c = 2 * System.Math.PI * r;

            double gp = present / total, ap = absent / total, lp = late / total;
            double gLen = gp * c, aLen = ap * c, lLen = lp * c;
            double gOff = 0, aOff = -(gp * c), lOff = -((gp + ap) * c);

            var sb = new StringBuilder();
            sb.Append($"<svg viewBox='0 0 150 150' class='nh-donut' xmlns='http://www.w3.org/2000/svg' role='img' aria-label='{E($"Attendance: {centreBig} {centreSmall}. Present {N(present)}, absent {N(absent)}, late {N(late)}.")}'>");
            sb.Append($"<circle cx='{N(cx)}' cy='{N(cy)}' r='{N(r)}' fill='none' stroke='#e6f6f8' stroke-width='16'/>");
            sb.Append($"<g transform='rotate(-90 {N(cx)} {N(cy)})'>");
            sb.Append($"<circle cx='{N(cx)}' cy='{N(cy)}' r='{N(r)}' fill='none' stroke='#1f9d57' stroke-width='16' stroke-dasharray='{N(gLen)} {N(c - gLen)}' stroke-dashoffset='{N(gOff)}'/>");
            sb.Append($"<circle cx='{N(cx)}' cy='{N(cy)}' r='{N(r)}' fill='none' stroke='#e0a100' stroke-width='16' stroke-dasharray='{N(aLen)} {N(c - aLen)}' stroke-dashoffset='{N(aOff)}'/>");
            sb.Append($"<circle cx='{N(cx)}' cy='{N(cy)}' r='{N(r)}' fill='none' stroke='#d64545' stroke-width='16' stroke-dasharray='{N(lLen)} {N(c - lLen)}' stroke-dashoffset='{N(lOff)}'/>");
            sb.Append("</g>");
            sb.Append($"<text x='{N(cx)}' y='{N(cy - 2)}' text-anchor='middle' font-size='26' font-weight='700' fill='#2b2f33'>{E(centreBig)}</text>");
            sb.Append($"<text x='{N(cx)}' y='{N(cy + 18)}' text-anchor='middle' font-size='13' fill='#5b646c'>{E(centreSmall)}</text>");
            sb.Append("</svg>");
            return sb.ToString();
        }

        public static string LineChart(string[] labels, System.Collections.Generic.List<ChartSeries> series, double minY, double maxY)
        {
            double w = 600, h = 250, padL = 40, padR = 16, padT = 18, padB = 40;
            double plotW = w - padL - padR, plotH = h - padT - padB;
            int n = labels.Length;

            double X(int i) => n <= 1 ? padL + plotW / 2 : padL + plotW * i / (n - 1);
            double Y(double v) => padT + plotH * (1 - (v - minY) / (maxY - minY));

            var sb = new StringBuilder();
            sb.Append($"<svg viewBox='0 0 {N(w)} {N(h)}' class='nh-linechart' xmlns='http://www.w3.org/2000/svg' role='img' aria-label='{E(Describe(labels, series))}'>");

            double step = (maxY - minY) / 5.0;
            for (double g = minY; g <= maxY + 0.001; g += step)
            {
                sb.Append($"<line x1='{N(padL)}' y1='{N(Y(g))}' x2='{N(w - padR)}' y2='{N(Y(g))}' stroke='#e4eff1' stroke-width='1'/>");
                sb.Append($"<text x='{N(padL - 8)}' y='{N(Y(g) + 3)}' text-anchor='end' font-size='11' fill='#5b646c'>{N(g)}</text>");
            }

            for (int i = 0; i < n; i++)
            {
                sb.Append($"<text x='{N(X(i))}' y='{N(h - 14)}' text-anchor='middle' font-size='11' fill='#5b646c'>{E(labels[i])}</text>");
            }

            foreach (var s in series)
            {
                var pts = new StringBuilder();
                for (int i = 0; i < s.Values.Length && i < n; i++)
                {
                    if (i > 0) pts.Append(' ');
                    pts.Append($"{N(X(i))},{N(Y(s.Values[i]))}");
                }
                sb.Append($"<polyline points='{pts}' fill='none' stroke='{SafeColor(s.Color)}' stroke-width='2.5' stroke-linejoin='round'/>");
                for (int i = 0; i < s.Values.Length && i < n; i++)
                {
                    sb.Append($"<circle cx='{N(X(i))}' cy='{N(Y(s.Values[i]))}' r='4' fill='#ffffff' stroke='{SafeColor(s.Color)}' stroke-width='2.5'/>");
                }
            }

            sb.Append("</svg>");
            return sb.ToString();
        }

        private static string Describe(string[] labels, System.Collections.Generic.List<ChartSeries> series)
        {
            if (labels.Length == 0 || series.Count == 0)
            {
                return "Line chart with no data.";
            }

            var parts = new System.Collections.Generic.List<string>();
            foreach (var s in series)
            {
                if (s.Values.Length == 0)
                {
                    continue;
                }

                var last = System.Math.Min(s.Values.Length, labels.Length) - 1;
                parts.Add($"{s.Name} from {N(s.Values[0])} in {labels[0]} to {N(s.Values[last])} in {labels[last]}");
            }

            return $"Line chart, {labels[0]} to {labels[^1]}. " + string.Join("; ", parts) + ".";
        }
    }
}
