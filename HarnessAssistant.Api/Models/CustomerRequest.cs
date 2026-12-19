namespace HarnessAssistant.Api.Models
{
    public record CustomerRequest(
        int Id,
        string From,
        string Subject,
        string Body,
        DateTime ReceivedAt,
        RequestStatus Status = RequestStatus.New
    );
    
   
    
}
