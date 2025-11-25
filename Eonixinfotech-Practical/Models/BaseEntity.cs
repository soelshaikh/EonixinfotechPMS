using System.ComponentModel.DataAnnotations;

namespace Eonixinfotech_Practical.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }

        protected BaseEntity()
        {
            CreatedDate = DateTime.Now;
        }
    }
}