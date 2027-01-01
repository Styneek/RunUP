using System.Globalization;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace RunUp.TagHelpers
{
    [HtmlTargetElement("fill-bar", TagStructure = TagStructure.WithoutEndTag)]
    public class FillBarTagHelper : TagHelper
    {
        public int Registered { get; set; }
        public int Limit { get; set; }
        public bool ShowLabel { get; set; } = true;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var ratio = Limit > 0 ? Math.Min(1.0, (double)Registered / Limit) : 0;
            var modifier = ratio >= 1 ? " fill--full" : ratio >= 0.9 ? " fill--last" : "";
            var width = (ratio * 100).ToString("0.#", CultureInfo.InvariantCulture);
            var free = Math.Max(0, Limit - Registered);

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "fill" + modifier);
            output.Attributes.SetAttribute("role", "meter");
            output.Attributes.SetAttribute("aria-valuemin", "0");
            output.Attributes.SetAttribute("aria-valuemax", Limit);
            output.Attributes.SetAttribute("aria-valuenow", Registered);
            output.Attributes.SetAttribute("aria-label", $"Zapisanych {Registered} z {Limit}");

            var label = ShowLabel
                ? $"<div class=\"fill__row d-flex justify-content-between\"><span><b>{Registered}</b> / {Limit} zapisanych</span><span>{(free > 0 ? $"wolne: {free}" : "komplet")}</span></div>"
                : "";

            output.Content.SetHtmlContent($"{label}<div class=\"fill__bar\"><i style=\"width:{width}%\"></i></div>");
        }
    }
}

