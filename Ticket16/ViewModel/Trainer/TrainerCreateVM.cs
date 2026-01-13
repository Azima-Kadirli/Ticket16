namespace Ticket16.ViewModel.Trainer;

public class TrainerCreateVM
{
    public string Name { get; set; }
    public string Description { get; set; }
    public IFormFile Image {  get; set; }
    public int CategoryId { get; set; }
}