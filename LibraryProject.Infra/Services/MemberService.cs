using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;
using LibraryProject.Core.Models;

namespace LibraryProject.Core.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepository;

        public MemberService(IMemberRepository _memberRepository)
        {
            memberRepository = _memberRepository;
        }

        public List<Member> GetAllMembers() => memberRepository.GetAllMembers();

        public Member? GetMemberById(int id) => memberRepository.GetMemberById(id);

        public Member? GetMemberByEmail(string email) => memberRepository.GetMemberByEmail(email);

        public int CreateMember(string fullName, string email, string phone, string address) =>
            memberRepository.CreateMember(fullName, email, phone, address);

        public void UpdateMember(int id, string fullName, string email, string phone, string address, string status) =>
            memberRepository.UpdateMember(id, fullName, email, phone, address, status);

        public void DeleteMember(int id) => memberRepository.DeleteMember(id);
    }
}

