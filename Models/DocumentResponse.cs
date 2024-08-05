using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MofRoboReport.Models
{
    public class DocumentResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("source")]
        public string? Source { get; set; }
        [JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonPropertyName("signatureStatus")]
        public string? SignatureStatus { get; set; }
        [JsonPropertyName("extension")]
        public string? Extension { get; set; }
        [JsonPropertyName("folderId")]
        public int FolderId { get; set; }
        [JsonPropertyName("ownerId")]
        public int OwnerId { get; set; }
        [JsonPropertyName("allowDisagreement")]
        public bool AllowDisagreement { get; set; }
    }
}
