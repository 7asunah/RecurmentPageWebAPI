using System.Collections.Generic;

namespace RecurmentPageWebAPI.DTOs
{
    public class ClientDto
    {
        public int ClientId { get; set; }
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public string PhoneNumber { get; set; }
        public List<ContractDto> Contracts { get; set; }
    }
}
