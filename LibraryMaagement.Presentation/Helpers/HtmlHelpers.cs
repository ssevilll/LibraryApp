using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryMaagement.Presentation.Helpers
{
    public static class HtmlHelpers
    {
        public static IHtmlContent StarRow(this IHtmlHelper helper, decimal rating)
        {
            var full = (int)Math.Floor(rating);
            var half = rating - full >= 0.5m;
            var stars = "";

            for (int i = 0; i < 5; i++)
            {
                if (i < full)
                    stars += $@"<span class=""star filled"">?</span>";
                else if (i == full && half)
                    stars += $@"<span class=""star half"">?</span>";
                else
                    stars += $@"<span class=""star empty"">?</span>";
            }

            var html = $@"<span class=""rating d-inline-flex align-items-center gap-2"" title=""{rating} out of 5 stars"">{stars} <span class=""text-muted-2 small"">{rating:F1}</span></span>";
            return new HtmlString(html);
        }
    }
}

