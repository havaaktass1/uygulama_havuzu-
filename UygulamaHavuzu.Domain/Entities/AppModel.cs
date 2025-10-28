namespace UygulamaHavuzu.Domain.Entities
{
    public class AppModel
    {
        public string Name { get; set; } = string.Empty;          
        public string Description { get; set; } = string.Empty;  
        public string Route { get; set; } = string.Empty;         
        public string Icon { get; set; } = string.Empty;          
        public string ButtonColor { get; set; } = "primary"; 
        public string BackgroundColor { get; set; } = "#ffffff"; 
        public string TextColor { get; set; } = "#000000";       
    }
}