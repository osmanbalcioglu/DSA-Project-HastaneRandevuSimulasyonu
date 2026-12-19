using System.Globalization;
using System.Net;
using System.Text;
using HastaneRandevuSimulasyonu.Controllers;
using HastaneRandevuSimulasyonu.Data;
using HastaneRandevuSimulasyonu.Models;

namespace HastaneRandevuSimulasyonu.Services
{
    // Hastane krokisini SVG olarak üretir. Razor, <text> etiketini kendi özel yapısı için kullandığından
    // SVG metin öğeleri burada metin olarak üretilir; konum adları HTML olarak kodlanır.
    // Tüm konumlar aynı renktedir; seçili rota turuncu çizgiyle vurgulanır.
    public static class KrokiSvgBuilder
    {
        private const string NodeColor = "#14197a";
        private const string RouteColor = "#ff6b1a";
        private const string EdgeColor = "#c9d5ea";

        public static string Build(
            IEnumerable<HospitalLocation> locations,
            IEnumerable<HospitalConnection> connections,
            IEnumerable<RouteSegment> route)
        {
            var locationCodes = new HashSet<string>(locations.Select(l => l.Code), StringComparer.OrdinalIgnoreCase);
            var routeList = route.ToList();
            var sb = new StringBuilder();

            sb.Append("<svg viewBox=\"-12 -14 144 112\" role=\"img\" aria-label=\"Hastane krokisi\">");
            sb.Append("<rect x=\"-12\" y=\"-14\" width=\"144\" height=\"112\" rx=\"6\" fill=\"#f7fafe\" />");

            foreach (var c in connections)
            {
                if (c.FromLocation == null || c.ToLocation == null)
                    continue;

                var fromNode = CampusMapCatalog.Nodes.FirstOrDefault(n => n.Code == c.FromLocation.Code);
                var toNode = CampusMapCatalog.Nodes.FirstOrDefault(n => n.Code == c.ToLocation.Code);
                if (fromNode == null || toNode == null)
                    continue;

                bool onRoute = routeList.Any(seg =>
                    (seg.From == c.FromLocation.Code && seg.To == c.ToLocation.Code) ||
                    (seg.From == c.ToLocation.Code && seg.To == c.FromLocation.Code));

                string color = onRoute ? RouteColor : EdgeColor;
                string width = onRoute ? "3.5" : "1.5";
                sb.Append($"<line x1=\"{N(fromNode.X)}\" y1=\"{N(fromNode.Y)}\" x2=\"{N(toNode.X)}\" y2=\"{N(toNode.Y)}\" stroke=\"{color}\" stroke-width=\"{width}\" stroke-linecap=\"round\" />");

                // Dikey kenarlarda etiket çizginin sağına alınır; node adlarıyla çakışmaz.
                bool vertical = Math.Abs(fromNode.X - toNode.X) < 0.5;
                double labelX = vertical ? (fromNode.X + toNode.X) / 2.0 + 9 : (fromNode.X + toNode.X) / 2.0;
                double labelY = vertical ? (fromNode.Y + toNode.Y) / 2.0 : (fromNode.Y + toNode.Y) / 2.0 - 1.5;
                string anchor = vertical ? "start" : "middle";
                sb.Append($"<text x=\"{N(labelX)}\" y=\"{N(labelY)}\" text-anchor=\"{anchor}\" font-size=\"4\" font-weight=\"600\" fill=\"#3567b0\" stroke=\"#f7fafe\" stroke-width=\"1.4\" paint-order=\"stroke\">{N(c.DistanceMeters)} m</text>");
            }

            foreach (var node in CampusMapCatalog.Nodes.Where(n => locationCodes.Contains(n.Code)))
            {
                sb.Append($"<circle cx=\"{N(node.X)}\" cy=\"{N(node.Y)}\" r=\"4.5\" fill=\"{NodeColor}\" stroke=\"#ffffff\" stroke-width=\"1.2\" />");
                sb.Append($"<text x=\"{N(node.X)}\" y=\"{N(node.Y - 7)}\" text-anchor=\"middle\" font-size=\"5\" font-weight=\"700\" fill=\"{NodeColor}\">{Enc(node.Code)}</text>");
                sb.Append($"<text x=\"{N(node.X)}\" y=\"{N(node.Y + 9)}\" text-anchor=\"middle\" font-size=\"3.4\" fill=\"#5b6b8a\">{Enc(node.Name)}</text>");
            }

            sb.Append("</svg>");
            return sb.ToString();
        }

        private static string N(double value) => value.ToString("0.#", CultureInfo.InvariantCulture);

        private static string Enc(string text) => WebUtility.HtmlEncode(text);
    }
}
