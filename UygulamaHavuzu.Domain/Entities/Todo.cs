using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UygulamaHavuzu.Domain.Entities
{
    public class Todo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = null!;

        [Column("is_completed")]
        public bool IsCompleted { get; set; } = false;

        [Column("user_id")]
        public int UserId { get; set; }
    }
}