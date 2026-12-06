using Newtonsoft.Json;

namespace SME_Portal.Helpers
{
    public class PolicyCode
    {
        public string Policy { get; set; }
        public int Year { get; set; }
        public string prefx { get; set; }
        public int Serial { get; set; }

        public string CreateCode()
        {
            return JsonConvert.SerializeObject(this);
        }
        public string ReturnPolicyCode()
        {
            return $"{Policy}-{Year}-{prefx}-{Serial}";
        }
    }
}
