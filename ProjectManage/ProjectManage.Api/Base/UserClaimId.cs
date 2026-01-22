namespace ProjectManage.Api.Base
{
    public class UserClaimId
    {
        private string?  Id { get; set; }
        public UserClaimId(string? id) {  Id = id; }
        public string? GetId()
        {
            return Id;
        }
    }
}
