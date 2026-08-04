using System.ComponentModel.DataAnnotations;

namespace SuPapers.Models
    {
    public class Account 
        {
        public int AccountId { get; set; } = 0;
        public int AuthorId { get; set; } = 0;
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public int AccountTags { get; set; } = 0; //1:Active 2:Admin
        }
    public class Author
        {
        public int AuthorId { get; set; } = 0;
        public int DepartmentId { get; set; } = 0;
        public string AuthorNameEn { get; set; } = "";
        public string AuthorNameFa { get; set; } = "";
        public int NationalId { get; set; } = 0;
        public string Mobile { get; set; } = "";
        public string Email { get; set; } = "";
        public int AuthorTags { get; set; } = 0;
        public int AccountTags { get; set; } = 0;
        public List<Paper> Papers { get; set; } = new List<Paper> ();
        }
    public class Country
        {
        public int CountryId { get; set; } = 0;
        public string CountryEn { get; set; } = "";
        }
    public class Department
        {
        public int DepartmentId {get; set;}
        public string DepartmentFa { get; set; } = "";
        }
    public class Journal
        {
        public int JournalId {get; set;}
        public string JournalEn { get; set; } = "";
        public string JournalFa { get; set; } = "";
        }
    public class Logx
        {
        public DateTime LogDateTime { get; set; } = new DateTime ();
        public string LogString { get; set; }="";
        }
    public class PaperAuthor
        {
        public int PaperAuthorId { get; set; } = 0;
        public int PaperId { get; set; } = 0;
        public int AuthorId { get; set; } = 0;
        public int ZOrder { get; set; } = 1;
        public int PercentShare { get; set; } = 100;
        public int PaperAuthorTags { get; set; } = 0; //1:student? 2:affiliated? 4:corresponding? 8:recordCreator?
        public string AuthorNameEn { get; set; } = "";
        public string AuthorNameFa { get; set; } = "";
        public bool IsStudent
            {
            get => (PaperAuthorTags & 1) == 1;
            set 
                {
                if (value)
                    PaperAuthorTags |= 1;
                else
                    PaperAuthorTags &= ~1;
                }
            }
        public bool Affiliated
            {
            get => (PaperAuthorTags & 2) == 2;
            set 
                {
                if (value)
                    PaperAuthorTags |= 2;
                else
                    PaperAuthorTags &= ~2;
                }
            }
        public bool Corresponding
            {
            get => (PaperAuthorTags & 4) == 4;
            set 
                {
                if (value)
                    PaperAuthorTags |= 4;
                else
                    PaperAuthorTags &= ~4;
                }
            }
        }
    public class PaperField
        {
        public int PaperFieldId { get; set; } = 0;
        public string PaperFieldEn { get; set; } = "";
        public string PaperFieldFa { get; set; } = "";
        }
    public class Paper
        {
        public int PaperId { get; set; } = 0;
        public int PaperTypeId { get; set; } = 0;
        public int PaperFieldId { get; set; } = 0;
        public string PaperLang { get; set; } = "";
        public int YearEn { get; set; } = 0;
        public int YearFa { get; set; } = 0;
        public string PaperTitleEn { get; set; } = "";
        public string PaperTitleFa { get; set; } = "";
        public string Publisher { get; set; } = "";
        public string Detail { get; set; } = "";
        public string DOI { get; set; } = "";
        public string URLx { get; set; } = "";
        public string PaperNotes { get; set; } = "";
        public string FirstAuthorName { get; set; } = "";
        public int PaperTags { get; set; } = 0; // bit1:approved? bit2:with Author?  
        public List<PaperAuthor> Authors { get; set; } = new List<PaperAuthor> ();
        }
    public class PaperType
        {
        public int PaperTypeId { get; set; } = 0;
        public string PaperTypeFa { get; set; } = "";
        public int PaperTypeCat { get; set; } = 0;
        }
    public class PaperAttachment
        {
        public int PaperAttachmentId { get; set; } = 0;
        public int PaperId { get; set; } = 0;
        public int UploadByAuthorId { get; set; } = 0;
        public string PaperAttachmentType { get; set; } = "";
        public string PaperAttachmentFileName { get; set; } = "";
        public byte[]? PaperAttachmentContent { get; set; }
        public DateTimeOffset PaperAttachmentUploadDateTime { get; set; }
        public string UploadByAuthorName { get; set; } = "";
        }
    }
