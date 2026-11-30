using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.ChineseZodiac
{
    /// <summary>
    /// Query options for the Chinese Zodiac API
    /// </summary>
    public class ChineseZodiacQueryOptions
    {
        /// <summary>
        /// The date in YYYY-MM-DD format (years 1900-2100). A year alone (1985) returns that year's animal, with a note that births before its Chinese New Year belong to the previous animal
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }
    }
}
