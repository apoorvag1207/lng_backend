namespace lng_api.Entities
{
    public class BaseEntity
    {
        public DateTime CreatedDateTime { get; set; }

        public DateTime ModifiedDateTime { get; set; }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
