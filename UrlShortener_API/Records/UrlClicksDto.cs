namespace UrlShortener_API.Records
{
    public class UrlClicksDto
    {
        public string ShortUrl { get; set; }
        public string OriginalUrl { get; set; }

        public int Clicks { get; set; }
        //public Url
    }
}
