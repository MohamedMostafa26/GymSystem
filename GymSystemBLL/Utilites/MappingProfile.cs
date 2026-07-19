using AutoMapper;
using GymSystemBLL.ViewModel.SessionViewModel;
using GymSystemDAL.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.Utilites
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            MapSession();
        }
        private void MapSession()
        {

            CreateMap<Session, SessionViewModel>().ForMember(dest=>dest.CategoryName,opt=>opt.MapFrom(src=>src.Category.Name));
            CreateMap<Session, SessionViewModel>().ForMember(dest=>dest.TrainerName,opt=>opt.MapFrom(src=>src.Trainer.Name));
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();
            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();


        }


    }
}
