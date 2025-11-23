using TaskApp_oop;

PersonUser personUser = new PersonUser(Status.Single, new DateTime(2000, 08, 25))
{
    Name = "Ayham",
    PhoneNumber = "0790372238",
    DateOfBirth = new DateTime(2000, 08, 25),
    status = Status.Single,



};

personUser.Email = "ayhamali@gmail,com";


Permissions perm1 = new Permissions("Ahmad");
Permissions perm2 = new Permissions("Zaid");
personUser.AddPermission(perm1);
personUser.AddPermission(perm2);
personUser.HoldPermission(perm1);
personUser.ShowInfo();
var searchResults = personUser.Search("Ahmad", true);
foreach (var perm in searchResults)
{
    Console.WriteLine($"- Permission Name: {perm.Name}, IsHold: {perm.IsHold}");
}
Console.WriteLine($"Person User Info:Name: {personUser.Name},Phone Number: {personUser.PhoneNumber},Date of Birth: {personUser.DateOfBirth},Status: {personUser.status},Age: {personUser.Age},ID: {personUser.Id}, email : {personUser.Email}");
Console.WriteLine("--------------------------------------------------");
CompnayUser compnayUser = new CompnayUser()
{
    Name = "TechCorp",
    PhoneNumber = "0781234567",
    UnifiedNumber = "1844",
    ExpirDate = new DateTime(2025, 12, 31)
};
Console.WriteLine($"Company User Info:Name: {compnayUser.Name},Phone Number: {compnayUser.PhoneNumber},Unified Number: {compnayUser.UnifiedNumber},Expiration Date: {compnayUser.ExpirDate},Is Expired: {compnayUser.IsExpired},ID: {compnayUser.Id}");