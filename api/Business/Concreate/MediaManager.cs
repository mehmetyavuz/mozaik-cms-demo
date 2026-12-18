using AutoMapper;
using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Media;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class MediaManager : IMediaService
    {
        private readonly IMediaDal _mediaDal;
        private readonly IMapper _mapper;
        public MediaManager(IMediaDal mediaDal, IMapper mapper)
        {
            _mediaDal = mediaDal;
            _mapper = mapper;
        }

        public IDataResult<List<DTOMedia>> GetAll()
        {
            var result = new List<DTOMedia>();
            var media = _mediaDal.GetAll();

            foreach (var medias in media)
            {
                var dtomediaList = new DTOMedia()
                {
                    Status = medias.IsDeleted,
                    Url = medias.URL,
                    ContentId = medias.ContentId,
                    MediaType = medias.MediaType
                };
                result.Add(dtomediaList);
            }
            return new SuccessDataResult<List<DTOMedia>>(result);
        }

        public IResult MediaCreate(DTOMediaCreate model)
        {
            if (model != null)
            {
                var data = _mapper.Map<Media>(model);
                _mediaDal.Add(data);
            }
            return new SuccessResult(Messages.MediaSuccessAdded);
        }

        public IResult MediaRemove(DTOMediaRemove model)
        {
            var result = _mediaDal.GetAll(x => x.Id == model.Id).ToList();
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
                _mediaDal.Update(item);
            }

            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult MediaUpdate(DTOMediaUpdate model)
        {
            if (model.Id != null)
            {

                var data = _mediaDal.Get(x => x.Id == model.Id);

                if (data != null)
                {
                    data.IsDeleted = model.Status;
                    data.MediaType = model.MediaType;
                    data.URL = model.Url;
                    data.UpdateDate = DateTime.Now;

                    _mediaDal.Update(data);
                }
                else
                {
                    return new ErrorResult(Messages.SiteIdNotFound);
                }

            }
            return new SuccessResult(Messages.MediaSuccessUpdated);
        }
    }
}
