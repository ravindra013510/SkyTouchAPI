namespace SkyTouchApi.Models
{
    public class menu
    {
        public int id_menu { get; set; } = 0;
        public string menu_name { get; set; } = "";
        public string display_name { get; set; } = "";

        public int Id_parent_menu { get; set; }= 0;
        public int Id_role { get; set; } = 0;
    }
}
