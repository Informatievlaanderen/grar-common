namespace Be.Vlaanderen.Basisregisters.GrAr.Oslo.Adres
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// De gemeente die deel uitmaakt van het adres.
    /// </summary>
    public class AdresHeeftGemeentenaam
    {
        /// <summary>
        /// Het linked-data type van de gemeentenaam.
        /// </summary>
        [JsonProperty("@type", Required = Required.DisallowNull, Order = 0)]
        public string Type => "Gemeentenaam";

        /// <summary>
        /// De gemeentenamen van de gemeente.
        /// </summary>
        [JsonProperty("gemeentenaam", Required = Required.DisallowNull, Order = 2)]
        public List<GeografischeNaam> Gemeentenamen { get; set; }

        /// <summary>
        /// De gemeentenaam afgeleid van de gemeente.
        /// </summary>
        [JsonProperty("isAfgeleidVan", Required = Required.DisallowNull, Order = 2)]
        public AdresHeeftGemeentenaamAfgeleidVan IsAfgeleidVan { get; set; }

        public AdresHeeftGemeentenaam(string objectId, Uri detail, List<GeografischeNaam> gemeenteNamen)
        {
            Gemeentenamen = gemeenteNamen;
            IsAfgeleidVan = new AdresHeeftGemeentenaamAfgeleidVan(objectId, detail);
        }
    }

    /// <summary>
    /// De gemeentenaam afgeleid van de gemeente.
    /// </summary>
    public class AdresHeeftGemeentenaamAfgeleidVan
    {
        /// <summary>
        /// De unieke en persistente identificator van de gekoppelde gemeente (volgt de Vlaamse URI-standaard).
        /// </summary>
        [JsonProperty("@id", Required = Required.DisallowNull, Order = 1)]
        public string Id { get; set; }

        /// <summary>
        /// De object identificator van de gekoppelde gemeente.
        /// </summary>
        [JsonProperty("objectId", Required = Required.DisallowNull, Order = 2)]
        public string ObjectId { get; set; }

        /// <summary>
        /// De URL die de details van de meest recente versie van de gekoppelde gemeente weergeeft.
        /// </summary>
        [JsonProperty("detail", Required = Required.DisallowNull, Order = 3)]
        public Uri Detail { get; set; }

        public AdresHeeftGemeentenaamAfgeleidVan(
            string objectId,
            Uri detail)
        {
            Id = OsloNamespaces.Gemeente.ToPuri(objectId);
            ObjectId = objectId;
            Detail = detail;
        }
    }
}
