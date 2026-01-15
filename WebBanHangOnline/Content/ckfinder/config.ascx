<%@ Control Language="C#" AutoEventWireup="false"
    Inherits="CKFinder.Settings.ConfigFile" %>
<%@ Import Namespace="System" %>
<%@ Import Namespace="System.Collections" %>
<%@ Import Namespace="System.Web" %>
<%@ Import Namespace="CKFinder.Settings" %>

<script runat="server">

    // =========================
    // AUTHENTICATION
    // =========================
    public override bool CheckAuthentication()
    {
        // TODO: bạn có thể kiểm tra login admin ở đây
        // Hiện tại cho phép toàn bộ (DEV)
        return true;
    }

    // =========================
    // MAIN CONFIG
    // =========================
    public override void SetConfig()
    {
        base.SetConfig();

        // =========================
        // LICENSE (để trống = demo)
        // =========================
        LicenseName = "";
        LicenseKey  = "";

        // =========================
        // PATH
        // =========================
        BaseUrl = "/Uploads/";
        BaseDir = HttpContext.Current.Server.MapPath("~/Uploads/");

        // =========================
        // PLUGINS
        // =========================
        Plugins = new string[] { };

        PluginSettings = new Hashtable();

        // =========================
        // THUMBNAILS
        // =========================
        Thumbnails.Url = BaseUrl + "_thumbs/";
        Thumbnails.Dir = BaseDir + "_thumbs/";
        Thumbnails.Enabled = true;
        Thumbnails.DirectAccess = false;
        Thumbnails.MaxWidth = 100;
        Thumbnails.MaxHeight = 100;
        Thumbnails.Quality = 80;

        // =========================
        // IMAGES
        // =========================
        Images.MaxWidth = 1600;
        Images.MaxHeight = 1200;
        Images.Quality = 80;

        CheckSizeAfterScaling = true;

        // =========================
        // SECURITY
        // =========================
        DisallowUnsafeCharacters = false;
        CheckDoubleExtension = true;
        ForceSingleExtension = false;

        HtmlExtensions = new string[] { "html", "htm", "xml", "js" };

        HideFolders = new string[] { ".*", "CVS" };
        HideFiles   = new string[] { ".*" };

        SecureImageUploads = true;

        RoleSessionVar = "CKFinder_UserRole";

        // =========================
        // ACCESS CONTROL
        // =========================
        AccessControl acl = AccessControl.Add();
        acl.Role = "*";
        acl.ResourceType = "*";
        acl.Folder = "/";

        acl.FolderView   = true;
        acl.FolderCreate = true;
        acl.FolderRename = true;
        acl.FolderDelete = true;

        acl.FileView   = true;
        acl.FileUpload = true;
        acl.FileRename = true;
        acl.FileDelete = true;

        // =========================
        // RESOURCE TYPES
        // =========================
        DefaultResourceTypes = "";

        ResourceType type;

        // ----- FILES -----
        type = ResourceType.Add("Files");
        type.Url = BaseUrl + "files/";
        type.Dir = BaseDir + "files/";
        type.MaxSize = 0;
        type.AllowedExtensions = new string[]
        {
            "7z","aiff","asf","avi","bmp","csv","doc","docx",
            "gif","jpg","jpeg","png","pdf","ppt","pptx",
            "rar","zip","txt","xls","xlsx","mp3","mp4"
        };
        type.DeniedExtensions = new string[] { };

        // ----- IMAGES -----
        type = ResourceType.Add("Images");
        type.Url = BaseUrl + "images/";
        type.Dir = BaseDir + "images/";
        type.MaxSize = 0;
        type.AllowedExtensions = new string[]
        {
            "bmp","gif","jpg","jpeg","png"
        };
        type.DeniedExtensions = new string[] { };

        // ----- FLASH -----
        type = ResourceType.Add("Flash");
        type.Url = BaseUrl + "flash/";
        type.Dir = BaseDir + "flash/";
        type.MaxSize = 0;
        type.AllowedExtensions = new string[] { "swf", "flv" };
        type.DeniedExtensions = new string[] { };
    }

</script>
