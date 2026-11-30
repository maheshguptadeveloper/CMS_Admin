namespace CMS_Admin.Models
{
    public class ModuleItem
    {
        public long ModuleId { get; set; }
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public long? ParentModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string ModuleCode { get; set; } = string.Empty;
        public string? Route { get; set; }
        public string? Icon { get; set; }
        public bool IsMenu { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public bool IsPublished { get; set; } = true;
        public bool DisplayOnWeb { get; set; } = true;
        public int SortOrder { get; set; } = 0;
        public string? Tag { get; set; }
        public string? Comments { get; set; }
        public string IPAddress { get; set; } = "127.0.0.1";
        public string CreatedBy { get; set; } = "ADMIN";
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public string Id { get; set; } = Guid.NewGuid().ToString();

        // Permissions assigned to this module for current user
        public List<string> Permissions { get; set; } = new List<string>();
        // Submodules for nested Angular tree menu
        public List<ModuleItem> SubModules { get; set; } = new List<ModuleItem>();
    }
}

