using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using AutoMapper;

using Iprogs.Matesup.Models;
using Iprogs.Matesup.ExchangeProviderAPI.Models;

namespace Iprogs.Matesup.ExchangeProviderAPI.Controllers.API
{
    public class CommonController : ApiController
    {
        [HttpGet]
        public IHttpActionResult GetLookupCountry()
        {
            try
            {
                return Ok(CommonService.GetLookupCountry());
            }
            catch (Exception ex)
            {

            }

            return BadRequest();
        }

        [HttpGet]
        public IHttpActionResult GetLookupState(int CountryId)
        {
            try
            {
                return Ok(CommonService.GetLookupStateByCountryId(CountryId));
            }
            catch (Exception ex)
            {

            }

            return BadRequest();
        }

        [HttpGet]
        public IHttpActionResult GetLookupCity(int StateId)
        {
            try
            {
                return Ok(CommonService.GetLookupCityByStateId(StateId));
            }
            catch (Exception ex)
            {

            }

            return BadRequest();
        }

        [HttpGet]
        public IHttpActionResult GetLookupRoomType()
        {
            try
            {
                return Ok(CommonService.GetLookupRoomType());
            }
            catch (Exception ex)
            {

            }

            return BadRequest();
        }

        [HttpGet]
        public IHttpActionResult GetLookupRoomPrivacy()
        {
            try
            {
                return Ok(CommonService.GetLookupRoomPrivacy());
            }
            catch (Exception ex)
            {

            }

            return BadRequest();
        }
    }
}