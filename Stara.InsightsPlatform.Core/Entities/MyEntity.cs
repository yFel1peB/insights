namespace Stara.InsightsPlatform.Core.Entities
{
    public class MyEntity : BaseEntity
    {
        protected MyEntity() { }
        public MyEntity(string id) : base()
        {
            this.Id = id;

        }

        public string Id { get; private set; }

    }
}