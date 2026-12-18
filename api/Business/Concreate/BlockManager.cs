using AutoMapper;
using Business.Abstract;
using Core.Utilities.Business;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Block;
using Entity.Concreate;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IResult = Core.Utilities.Result.IResult;

namespace Business.Concreate
{
    public class BlockManager : IBlockService
    {
        private readonly IBlockDal _blockDal;
        
        private readonly IMapper _mapper;
        private readonly ISiteDal _siteDal;
        private readonly IFileService _fileService;
        public BlockManager(IBlockDal blockDal, ISiteDal siteDal, IFileService fileService, IMapper mapper)
        {
            _blockDal = blockDal;
            _mapper = mapper;
            _fileService = fileService;
            _siteDal = siteDal;
        }
        public IDataResult<List<DTOBlock>> GetAll()
        {
            var result = new List<DTOBlock>();
            var staffBlock = _blockDal.GetAll().ToList();
            if (staffBlock.Count > 0)
            {
                foreach (var item in staffBlock)
                {
                    var dtostaffBlocklist = new DTOBlock()
                    {
                        //LangCode = item.LangCode,
                        //Title = item.Title,
                        
                        //ImageUrl = item.ImageUrl,
                        //Url = item.Url,
                        SubTitle = item.SubTitle,
                        IsDeleted = item.IsDeleted,
                        //IsPublished = item.IsPublished
                    };
                    result.Add(dtostaffBlocklist);
                }
            }
            else
            {
                return new ErrorDataResult<List<DTOBlock>>(result, Messages.StaffBlockNotFound);
            }
            return new SuccessDataResult<List<DTOBlock>>(result);
        }

        public IResult BlockCreate([FromForm] DTOBlockCreate model, string domain)
        {
            Block blockitems = new Block();
            IResult result = BusinessRules.Run(

               GeneralFunctions.GeneralFunctions.CheckIfImageExtensionsAllow(model.ImageUrl.FileName),
               GeneralFunctions.GeneralFunctions.checkFileSize(model.ImageUrl.Length)
               );

            if (model != null || domain != null)
            {
                if (result.Success)
                {
                    var siteCheck = _siteDal.Get(x => x.Domain == domain);
                    string fileN = _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(siteCheck.Domain), "block");
                    if (siteCheck != null)
                    {
                        var data = _mapper.Map<Block>(model);
                        //blockitems.ImageUrl = fileN;
                        //blockitems.LangCode = data.LangCode;
                        //blockitems.Title = data.Title;
                        //blockitems.SubTitle = data.SubTitle;
                        //blockitems.Url = data.Url;
                        //blockitems.IsDeleted = data.IsDeleted;
                        //blockitems.IsPublished = data.IsPublished;
                        _blockDal.Add(blockitems);
                    }
                }
                else
                {
                    return new ErrorResult(Messages.BlockDomainNull);
                }
            }
            return new SuccessResult(Messages.StaffBlockSuccessAdded);
        }

        public IResult BlockRemove(DTOBlockRemove model)
        {
            var result = _blockDal.GetAll(x => x.Id == model.Id).ToList();
            foreach (var item in result)
            {
                if (item != null)
                {
                    item.IsDeleted = true;
                    item.UpdateDate = DateTime.Now;
                    //TODO:Tokendan gelen kullanıcı bilgisini al ( result.UpdateUserName = model.UpdateUserName;)
                }
                else
                {
                    return new ErrorResult(Messages.DeleteAllError);
                }
                _blockDal.Update(item);
            }

            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult BlockUpdate([FromForm] DTOBlockUpdate model, string domain)
        {

            if (model.ImageUrl != null)
            {
                IResult result = BusinessRules.Run(

              GeneralFunctions.GeneralFunctions.CheckIfImageExtensionsAllow(model.ImageUrl.FileName),
              GeneralFunctions.GeneralFunctions.checkFileSize(model.ImageUrl.Length)
              );
            }
            if (model.Id != null)
            {
                var sitecheck = _siteDal.Get(x => x.Domain==domain);
                string fileN = _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(sitecheck.Domain), "block");
                if (sitecheck != null)
                {
                    var data = _blockDal.Get(x => x.Id == model.Id);

                    if (data != null)
                    {
                        //data.LangCode = model.LangCode;
                        //data.Title = model.Title;
                        //data.SubTitle = model.SubTitle;
                        //data.ImageUrl = fileN;
                        //data.Url = model.Url;
                        //data.IsDeleted = model.IsDeleted;
                        //data.IsPublished = model.IsPublished;
                        //data.UpdateDate = DateTime.Now;
                        //_blockDal.Update(data);
                    }
                    else
                    {
                        return new ErrorResult(Messages.StaffBlockNotFound);
                    }
                }
                else
                {
                    return new ErrorResult(Messages.ForStaffBlockNotFound);
                }
            }
            return new SuccessResult(Messages.StaffBlockUpdateMessage);
        }
    }
}
