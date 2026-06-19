namespace SuPapers.Models
    {
    public class AppState
        {
        public AppState ()
            {
            Console.WriteLine ("... AppState instance created ...");
            }
        public event Action? OnChange;
        //APP
        public string? LoginStatus { get; private set; } = "";
        public void SetLoginStatus (string _LoginStatus) { LoginStatus = _LoginStatus; OnChange?.Invoke (); }
        public string? Cmd { get; private set; }
        public void SetCmd (string _Cmd) { Cmd = _Cmd; OnChange?.Invoke (); }
        public string? ReturnPage { get; private set; } = "";
        public void SetReturnPage (string _ReturnPage) { ReturnPage = _ReturnPage; OnChange?.Invoke (); }
        //User
        public string? Username { get; private set; }= "";
        public void SetUsername (string _Username) { Username = _Username; OnChange?.Invoke (); }
        public string? Password { get; private set; } = "";
        public void SetPassword (string _Password) { Password = _Password; OnChange?.Invoke (); }
        public string? UserRole { get; private set; } = "";
        public void SetUserRole (string _UserRole) { UserRole = _UserRole; OnChange?.Invoke (); }
        //Author
        public int? AuthorId { get; private set; } = 0;
        public void SetAuthorId (int _AuthorId) { AuthorId = _AuthorId; OnChange?.Invoke (); }
        public int? UserAuthorId { get; private set; } = 0; //Id of the user (author) that has loggedIn
        public void SetUserAuthorId (int _UserAuthorId) { UserAuthorId = _UserAuthorId; OnChange?.Invoke (); }
        public int? PaperAuthorId { get; private set; } = 0;
        public void SetPaperAuthorId (int _PaperAuthorId) { PaperAuthorId = _PaperAuthorId; OnChange?.Invoke (); }
        //Paper
        public int? PaperId { get; private set; } = 0;
        public void SetPaperId (int _PaperId) { PaperId = _PaperId; OnChange?.Invoke (); }
        }
    }
