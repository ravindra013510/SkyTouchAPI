using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace SkyTouchApi.Models
{
    public class Section
    {

        [JsonPropertyName("section_id")]
        public int? Id_Section { get; set; }

        [JsonPropertyName("section_name")]
        public string SectionName { get; set; }

        [JsonPropertyName("academic_year_id")]
        public int IdAcadmicYear { get; set; }

        [JsonPropertyName("academic_year")]
        public string? AcadmicYear { get; set; }
    }
}
