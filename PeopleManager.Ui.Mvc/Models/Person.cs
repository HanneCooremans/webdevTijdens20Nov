namespace PeopleManager.Ui.Mvc.Models
{
    public class Person
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? Email { get; set; }

        public int? FunctionId { get; set; }
        public Function? Function { get; set; }
    }
}
