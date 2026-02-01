using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using Microsoft.AspNet.Identity;
using System.IO;

using Iprogs.Matesup.Models;
using Iprogs.Matesup.ExchangeProviderAPI.Models;

namespace Iprogs.Matesup.ExchangeProviderAPI.Controllers
{
    [Authorize]
    public class LockerController : Controller
    {
        public JsonResult GetCurrentUserContext()
        {
            return Json(new { status = "Failure", responseText = "Error Occurred" }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProfileDetails()
        {
            try
            {
                var _userId = ContextService.UserId;
                var _profile = UserService.GetUserProfileByUserId(_userId);

                if (_profile == null)
                    return Json(new { status = "Failure", responseText = "Profile Not Found!" }, JsonRequestBehavior.AllowGet);

                return Json(new { status = "Success", UserProfile = _profile }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("LockerController.GetProfileDetails", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveProfileDetails(UserProfileMasterDTO UserProfile)
        {
            try
            {
                UserService.UpdateLastActiveByUserId(ContextService.UserId);
                if (UserService.CheckNickName(UserProfile.NickName, ContextService.UserId))
                {
                    return Json(new { status = "Failure", responseText = "Display Name Already Taken!" }, JsonRequestBehavior.AllowGet);
                }

                if (UserService.SaveUserProfile(UserProfile))
                {
                    ContextService.BuildUserContext(ContextService.UserId);
                    return Json(new { status = "Success", responseText = "Profile Saved Successfully!" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("LockerController.SaveProfileDetails", ex);
            }

            return Json(new { status = "Failure", responseText = "Error Occurred!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ProfilePicUpload()
        {
            try
            {
                UserService.UpdateLastActiveByUserId(ContextService.UserId);
                long _userId = ContextService.UserId;

                if (Request.Files.Count > 0)
                {
                    var profilePic = Request.Files[0];

                    if (profilePic.ContentLength > 204800)
                    {
                        return Json(new { status = "Failure", responseText = "Please upload file less than of 200 KB!" }, JsonRequestBehavior.AllowGet);
                    }

                    if (!MatesUpConstants.AllowedImageTypes.Contains(profilePic.ContentType.ToLower()))
                    {
                        return Json(new { status = "Failure", responseText = "Unsupported format! Please upload only .jpg, .jpeg, .png or .gif files!" }, JsonRequestBehavior.AllowGet);
                    }

                    using (Stream _stream = profilePic.InputStream)
                    {
                        BinaryReader _br = new BinaryReader(_stream);
                        var _pic = _br.ReadBytes((int)_stream.Length);

                        if (UserService.SaveProfilePic(_userId, _pic, profilePic.FileName))
                        {
                            return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("LockerController.ProfilePicUpload", ex);
            }

            return Json(new { status = "Failure", responseText = "Error occurred while uploading Profile Picture" }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetProfilePic()
        {
            try
            {
                return ProfilePic(ContextService.UserId);
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("LockerController.GetProfilePic", ex);
            }

            return null;
        }

        public ActionResult ProfilePic(long Id)
        {
            try
            {
                var _userProfile = UserService.GetUserProfilePicByUserId(Id);

                if (_userProfile != null && _userProfile.ProfilePic != null && _userProfile.ProfilePic.Length > 0)
                {
                    return File(_userProfile.ProfilePic, "image/jpeg", _userProfile.UserId + _userProfile.ProfilePicName);
                }
                else
                {
                    return Redirect("/Content/images/matesup.jpg");
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("LockerController.ProfilePic", ex);
            }

            return null;
        }

        public JsonResult GetFollowers(long UserId)
        {
            try
            {
                var _followers = UserService.GetFollowersByUserId(UserId, ContextService.UserId);

                if (_followers.Any())
                {
                    return Json(new { status = "Success", Followers = _followers }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("LockerController.GetFollowers", ex);
            }

            return Json(new { status = "Error", responseText = "Error Occured" }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFollowings(long UserId)
        {
            try
            {
                var _followings = UserService.GetFollowingsByUserId(UserId, ContextService.UserId);

                if (_followings.Any())
                {
                    return Json(new { status = "Success", Followings = _followings }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("LockerController.GetFollowers", ex);
            }

            return Json(new { status = "Error", responseText = "Error Occured" }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult FollowUser(long UserId)
        {
            try
            {
                if (UserId != ContextService.UserId && UserService.FollowUser(UserId, ContextService.UserId))
                {
                    return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("LockerController.GetFollowers", ex);
            }

            return Json(new { status = "Error", responseText = "Error Occured" }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UnFollowUser(long UserId)
        {
            try
            {
                if (UserId != ContextService.UserId && UserService.UnFollowUser(UserId, ContextService.UserId))
                {
                    return Json(new { status = "Success" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                LogService.WriteErrorLog("LockerController.GetFollowers", ex);
            }

            return Json(new { status = "Error", responseText = "Error Occured" }, JsonRequestBehavior.AllowGet);
        }
    }
}