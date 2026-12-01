namespace Be.Vlaanderen.Basisregisters.GrAr.Oslo.Adres
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// De straatnaam die deel uitmaakt van het adres.
    /// </summary>
    public class AdresHeeftStraatnaam
    {
        /// <summary>
        /// Het linked-data type van de straatnaam.
        /// </summary>
        [JsonProperty("@type", Required = Required.DisallowNull, Order = 0)]
        public string Type => "Straatnaam";

        /// <summary>
        /// De unieke en persistente identificator van de gekoppelde straatnaam (volgt de Vlaamse URI-standaard).
        /// </summary>
        [JsonProperty("@id", Required = Required.DisallowNull, Order = 1)]
        public string Id { get; set; }

        /// <summary>
        /// De object identificator van de gekoppelde straatnaam.
        /// </summary>
        [JsonProperty("objectId", Required = Required.DisallowNull, Order = 2)]
        public string ObjectId { get; set; }

        /// <summary>
        /// De URL die de details van de meest recente versie van de gekoppelde straatnaam weergeeft.
        /// </summary>
        [JsonProperty("detail", Required = Required.DisallowNull, Order = 3)]
        public Uri Detail { get; set; }

        /// <summary>
        /// De straatnamen in de officiële talen van de gemeente.
        /// </summary>
        [JsonProperty("straatnaam", Required = Required.DisallowNull, Order = 4)]
        public List<GeografischeNaam> Straatnaam { get; set; }

        /// <summary>
        /// De homonieme toevoegingen van de straatnaam.
        /// </summary>
        [JsonProperty("homoniemToevoeging", Required = Required.Default, DefaultValueHandling = DefaultValueHandling.Ignore, Order = 5)]
        public List<GeografischeNaam>? HomoniemToevoeging { get; set; }

        public AdresHeeftStraatnaam(string objectId, Uri detail, List<GeografischeNaam> straatnamen, List<GeografischeNaam>? homoniemToevoeging = null)
        {
            Id = OsloNamespaces.StraatNaam.ToPuri(objectId);
            ObjectId = objectId;
            Detail = detail;
            Straatnaam = straatnamen;
            HomoniemToevoeging = homoniemToevoeging;
        }
    }
}
