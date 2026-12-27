using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    /// <summary>
    /// Listing of corporation projects
    /// </summary>
    public class CorporationsProjectsListing : ModelBase<CorporationsProjectsListing>
    {
        #region Properties

        /// <summary>
        /// Cursor information for pagination
        /// </summary>
        [JsonPropertyName("cursor")]
        public Cursor Cursor { get; set; }

        /// <summary>
        /// List of projects
        /// </summary>
        [JsonPropertyName("projects")]
        public List<CorporationProject> Projects { get; set; }

        #endregion Properties
    }
}
