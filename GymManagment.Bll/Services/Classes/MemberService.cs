using GymManagment.Bll.Services.Interfaces;
using GymManagment.Bll.ViewModels.MemberViewModels;
using GymManagment.DAL.Models;
using GymManagment.DAL.Reposiitories.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.Bll.Services.Classes
{
    public class MemberService : ImemberService
    {
        private readonly IgenericRepository<Member> _MemberRepo;

        public MemberService(IgenericRepository<Member> MemberRepo)
        {
            _MemberRepo = MemberRepo;   
        }

        public async Task<bool> CreateMemberAsync(CreateMemberView member, CancellationToken ct)
        {
            var EmailExist = await _MemberRepo.Anysync(m => m.Email == member.Email, ct);

            var PhoneExist = await _MemberRepo.Anysync(m => m.Phone == member.Phone, ct);
            if (EmailExist || PhoneExist)
                return false;

            var newMember = new Member()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                gender = member.Gender,
                DateOfbirth = member.DateOfbirth,

                address = new address()
                {
                    buildingNo = member.BuildingNumber,
                    city = member.City,
                    street = member.Street
                },

                HealthRecord = new HealthRecord()
                {
                    bloodtype = member.HealthRecordViewModel.BloodType,
                    Weight = member.HealthRecordViewModel.Weight,
                    Height = member.HealthRecordViewModel.Height
                }
            };
            var result = await _MemberRepo.AddAsync(newMember, ct); 
            return result > 0;
        }

      

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct)
        {
            var Members = await _MemberRepo.GetallAsync(ct : ct);
            if (!Members.Any())
                return [];
            
                List <MemberViewModel> Memview = new List<MemberViewModel>();

            foreach (var member in Members)
            {
                var MemberViewmodel = new MemberViewModel()
                {
                       Id = member.id,
                       Name = member.Name,  
                       photo = member.photo,
                       Phone = member.Phone,
                       Email = member.Email,
                       gender = member.gender.ToString()

                };
                Memview.Add(MemberViewmodel);
            }
            return Memview;
        } 
    }
}
