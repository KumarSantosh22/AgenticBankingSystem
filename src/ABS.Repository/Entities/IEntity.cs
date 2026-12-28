using System.ComponentModel.DataAnnotations;

namespace ABS.Repository.Entities
{
    public interface IEntity<T>
    {
        [Key]
        public T Id { get; set; }
    }
}
