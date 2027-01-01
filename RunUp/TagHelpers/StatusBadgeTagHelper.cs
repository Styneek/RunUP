using Microsoft.AspNetCore.Razor.TagHelpers;
using RunUp.Models;
using RunUp.Services;

namespace RunUp.TagHelpers
{
    [HtmlTargetElement("status-badge", TagStructure = TagStructure.WithoutEndTag)]
    public class StatusBadgeTagHelper(IRegistrationStatusService statuses) : TagHelper
    {
        public int Registered { get; set; }
        public int Limit { get; set; }
        public DateTime StartDate { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var status = statuses.GetStatus(Registered, Limit, StartDate);

            var modifier = status switch
            {
                RegistrationStatus.Open => "open",
                RegistrationStatus.LastSpots => "last",
                RegistrationStatus.Full => "full",
                _ => "done"
            };

            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", $"status status--{modifier}");
            output.Content.SetContent(statuses.GetLabel(status));
        }
    }
}
