using GlobalProcurement.Domain.Entities.Common;

namespace GlobalProcurement.Domain.Entities
{
    public class ProductSpecification : BaseEntity
    {
        public string Key { get; set; }
        public string KeyEng { get; set; }
        public string KeyRu { get; set; }

        public string ValueEng { get; set; }
        public string Value { get; set; }

        public string ValueRu { get; set; }



        public Guid ProductId { get; set; }


        public Product Product { get; set; }
    }
}
