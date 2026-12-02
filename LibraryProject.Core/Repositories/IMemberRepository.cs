using LibraryProject.Core.Models;

namespace LibraryProject.Core.Interfaces.Repositories
{
    public interface IMemberRepository
    {
        List<Member> GetAllMembers();
        Member? GetMemberById(int id);
        Member? GetMemberByEmail(string email);
        int CreateMember(string fullName, string email, string phone, string address);
        void UpdateMember(int id, string fullName, string email, string phone, string address, string status);
        void DeleteMember(int id);
    }
}

