namespace DoctorScheduleManager.Entities
{
    public abstract class Entity<T> : IEntity<T>
    {
        public virtual T Id { get; set; } = default!;
    }
}