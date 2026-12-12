namespace WMS.Models.Request.Audit
{
    public class AddCtpatDocumentRequest
    {
        public string DocumentName { get; set; }
        public string Department { get; set; }
        public IFormFile FileDoc { get; set; }
        public string? Note { get; set; }
    }

    public class EditCtpatDocument {
        public int Id { get; set; }
        public string DocumentName { get; set; }
        public string Department { get; set; }
        public IFormFile FileDoc { get; set; }
        public string? Note { get; set; }
    }

    public class SearchDocument: PagingRequest
    {
        public string DocName { get; set; }
        public string Department { get; set; }
    }
}
