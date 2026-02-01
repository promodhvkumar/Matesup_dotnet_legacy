'use strict';

var app = angular
    .module("Matesup", ['ngRoute', 'ngSanitize', 'summernote', 'ngProgress', 'infinite-scroll']);

app.factory('interceptorNgProgress', t);

app.config(['$routeProvider', '$locationProvider', '$httpProvider', function ($routeProvider, $locationProvider, $httpProvider) {

    t.$inject = ['$injector'];

    //Progress Bar on Top hooked to HTTP Interceptors
    $httpProvider.interceptors.push('interceptorNgProgress');

    // enable html5Mode for pushstate ('#'-less URLs)
    $locationProvider.html5Mode(true);
    $locationProvider.hashPrefix('!');

    $routeProvider.when("/",
        {
            templateUrl: "/Home/Arena"
        }).
        when("/Home/Arena",
        {
            templateUrl: "/Home/Arena"
        }).
        when("/Chat/MyChats",
        {
            templateUrl: "/Chat/MyChats"
        }).
        when("/Chat/MyChats/:ChatId",
        {
            templateUrl: "/Chat/MyChats"
        }).
        when("/Manage/Index",
        {
            templateUrl: "/Manage/Index"
        })
        .when("/Manage/ChangePassword",
        {
            templateUrl: "/Manage/ChangePassword"
        })
        .when("/Manage/ManageLogins",
        {
            templateUrl: "/Manage/ManageLogins"
        })
        .when("/Chat/MyRooms",
        {
            templateUrl: "/Chat/MyRooms"
        })
        .when("/Chat/Search",
        {
            templateUrl: "/Chat/Search"
        })
        .when("/ChatRoom/:RoomName",
        {
            templateUrl: function (urlattr) {
                return "/ChatRoom/" + urlattr.RoomName;
            }
        })
        .otherwise({
            templateUrl: "/Home/Arena"
        });
}]);

app.filter("trustHtmlContent", ['$sce', $sce => htmlCode => $sce.trustAsHtml(htmlCode)]);

function t($injector) {
    var complete_progress, getNgProgress, ng_progress, working;
    ng_progress = null;
    working = false;

    getNgProgress = function () {
        ng_progress = ng_progress || $injector.get('ngProgress');
        if (ng_progress.count === null || ng_progress.count === undefined) {
            ng_progress = $injector.instantiate(ng_progress);
        }
        ng_progress.setHeight('0.2em');
        ng_progress.setColor('#EB2726');
        return ng_progress;
    };

    complete_progress = function () {
        var ngProgress;
        if (working) {
            ngProgress = getNgProgress();
            ngProgress.complete();
            return working = false;
        }
    };

    return {
        request: function (request) {
            var ngProgress;
            ngProgress = getNgProgress();
            if (request.method.toLowerCase() !== "get") {
                return request;
            }

            if (request.silent !== null && request.silent !== undefined && request.silent === true) {
                return request;
            }

            if (!working) {
                ngProgress.reset();
                ngProgress.start();
                working = true;
            }
            return request;
        },
        requestError: function (request) {
            complete_progress();
            return request;
        },
        response: function (response) {
            complete_progress();
            return response;
        },
        responseError: function (response) {
            complete_progress();
            return response;
        }
    };
}

app.run(['$rootScope', '$location', function ($rootScope, $location) {

    $rootScope.IsLoading = 0;
    $rootScope.TimeZoneOffset = new Date().getTimezoneOffset();
    $rootScope.CurrentUser = {};
    $rootScope.IsActive = 0;
    $rootScope.IsEdit = false;

    $rootScope.SelectedUser = {};
    $rootScope.SelectedRoom = {};

    $rootScope.NewNotifications = 0;
    $rootScope.NewMessagesChecker = null;

    $rootScope.NotificationMessages = [];
    $rootScope.TaggedChats = [];
    $rootScope.TaggedRooms = [];

    $rootScope.LookupRoomType = [];
    $rootScope.LookupRoomPrivacy = [];

    $rootScope.NewRoom = {};
    $rootScope.CreatedStatus = false;

    $rootScope.RedirectTo = function (url) {
        window.location = url;
    };

    $rootScope.NavigateTo = function (url) {
        $rootScope.closeNavBar();
        $location.url(url);
    };

    $rootScope.toggleNavBar = function () {
        $('#navbarToggle').click();
    };

    $rootScope.closeNavBar = function () {
        if ($('#navbarToggle').hasClass('toggled')) {
            $rootScope.toggleNavBar();
        }
    };
}]);

app.controller("MasterController", ['$scope', '$rootScope', '$http', '$timeout', 'ngProgressFactory', '$location',
    function ($scope, $rootScope, $http, $timeout, ngProgressFactory, $location) {

        $rootScope.ChatRoomRedirect = function () {
            $rootScope.ChatRoomName = $('#chatRoomRedirect').val();
            if ($rootScope.IsValid($rootScope.ChatRoomName)) {
                $rootScope.ClearChatRoomRedirect();
                //$location.path(redirect);
                $rootScope.GetRoomDetails();
                return true;
            }
            else {
                return false;
            }
        };

        $('#modalDOB').datetimepicker({
            format: 'L',
            minDate: moment().subtract(100, 'years').format(),
            maxDate: moment().subtract(13, 'years').format(),
            showTodayButton: false,
            showClose: true,
            ignoreReadonly: true,
            icons: {
                date: 'fa fa-calendar',
                up: 'fa fa-angle-up',
                down: 'fa fa-angle-down',
                previous: 'fa fa-caret-left',
                next: 'fa fa-caret-right',
                close: 'fa fa-close',
                clear: 'fa fa-trash'
            }
        });

        $rootScope.ModalDOBDatePicker = $('#modalDOB').data("DateTimePicker");

        $rootScope.ClearChatRoomRedirect = function () {
            $('#chatRoomRedirect').val('');
            $location.search('ReturnUrl', null);
        };

        $scope.Logout = function () {
            window.location.href = "/Account/LogOff";
        };

        $rootScope.GetUserContext = function () {
            var options = {
                url: '/Home/GetUserContext',
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: false,
                silent: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data !== "") {
                    $rootScope.CurrentUser = response.data;

                    if ($rootScope.CurrentUser.UserProfile.DOB !== null && $rootScope.CurrentUser.UserProfile.DOB !== undefined) {
                        $rootScope.ModalDOBDatePicker.date(moment($rootScope.CurrentUser.UserProfile.DOB));
                        $rootScope.CurrentUser.UserProfile.DOB = moment($rootScope.CurrentUser.UserProfile.DOB).format('L');
                    }
                    $rootScope.CurrentUser.UserProfile.Gender = $rootScope.CurrentUser.UserProfile.Gender.toString();
                    $scope.ModalSelectedCountry = $rootScope.CurrentUser.UserProfile.LookupCountry;
                    $scope.ModalSelectedState = $rootScope.CurrentUser.UserProfile.LookupState;
                    $scope.ModalSelectedCity = $rootScope.CurrentUser.UserProfile.LookupCity;

                    $rootScope.ModalProfilePicURL = '/Locker/GetProfilePic';
                }
                else {
                    bootbox.alert("Error Occurred");
                    window.location.href = "/Account/LogIn";
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                bootbox.alert("Error Occurred");
                window.location.href = "/Account/LogIn";
            });
        };

        $rootScope.GetUserContext();

        $rootScope.ConvertDateTime = function (dtstring) {
            var dt = new Date(dtstring);
            return moment(dt).subtract($scope.TimeZoneOffset, 'minutes').format('lll');
        };

        $rootScope.IsValid = function (obj) {
            if (obj !== null && obj !== undefined && obj !== '') {
                return true;
            }
            return false;
        };

        $rootScope.SelectUser = function (user) {
            $rootScope.SelectedUser = user;
            $rootScope.ResetUserModal();
            $rootScope.OpenUserModal();
        };

        $rootScope.SelectRoom = function (room) {
            $rootScope.SelectedRoom = room;

            if ($rootScope.SelectedRoom.RoomOwner || (!$rootScope.SelectedRoom.IsBlocked && $rootScope.SelectedRoom.AlreadyMember)) {
                $rootScope.GetToRoom();
            }
            else {
                $rootScope.OpenRoomModal();
            }
        };

        $rootScope.OpenUserModal = function () {

            $rootScope.ResetUserModal();

            $('#userModal').modal({
                backdrop: 'static',
                keyboard: true
            });
        };

        $rootScope.CloseUserModal = function () {
            $('#userModal').modal('hide');
        };

        $rootScope.ResetUserModal = function () {
            $rootScope.CloseUserModal();

            $rootScope.viewmoredetails = false;
            $rootScope.userActivitiesList = [];
            $rootScope.userFollowersList = [];
            $rootScope.userFollowingsList = [];
            $rootScope.UserChatRoomsList = [];

            $rootScope.hideUserExtraDetails();
        };

        $rootScope.hideUserExtraDetails = function () {
            $rootScope.showuseractivities = false;
            $rootScope.showfollowers = false;
            $rootScope.showfollowings = false;
            $rootScope.showuserchatrooms = false;
        };

        $rootScope.showUserActivitiesBox = function () {
            $rootScope.hideUserExtraDetails();
            $rootScope.showuseractivities = true;
        }

        $rootScope.showFollowersBox = function () {
            $rootScope.hideUserExtraDetails();
            $rootScope.showfollowers = true;

            $rootScope.GetFollowers($rootScope.SelectedUser.UserId);
        }

        $rootScope.showFollowingsBox = function () {
            $rootScope.hideUserExtraDetails();
            $rootScope.showfollowings = true;

            $rootScope.GetFollowings($rootScope.SelectedUser.UserId);
        }

        $rootScope.showUserChatRoomsBox = function () {
            $rootScope.hideUserExtraDetails();
            $rootScope.showuserchatrooms = true;

            $rootScope.GetUserChatRooms($rootScope.SelectedUser.UserId);
        }

        $rootScope.ViewMoreUserDetails = function () {
            $rootScope.viewmoredetails = !$rootScope.viewmoredetails;

            $rootScope.showFollowersBox();
        };

        $rootScope.OpenRoomModal = function () {
            $('#roomModal').modal({
                backdrop: 'static',
                keyboard: true
            });
        };

        $rootScope.CloseRoomModal = function () {
            $('#roomModal').modal('hide');
        };

        $rootScope.OpenNotificationModal = function () {
            $('#notificationModal').modal({
                backdrop: 'static',
                keyboard: true
            });
        };

        $rootScope.CloseNotificationModal = function () {
            $('#notificationModal').modal('hide');
        };

        $rootScope.OpenInfoModal = function () {
            $('#infoModal').modal({
                backdrop: 'static',
                keyboard: true
            });
        };

        $rootScope.CloseInfoModal = function () {
            $('#infoModal').modal('hide');
        };

        $rootScope.ResetInfoModal = function () {
            $rootScope.InfoModalBody = '';
        };

        $rootScope.OpenNewRoomModal = function () {
            $rootScope.CreatedStatus = false;
            $rootScope.EditedStatus = false;
            $('#newRoomModal').modal({
                backdrop: 'static',
                keyboard: true
            });
        };

        $rootScope.CloseNewRoomModal = function () {
            $rootScope.NewRoom = {};
            $('#newRoomModal').modal('hide');
        };

        $rootScope.ResetNewRoomModal = function () {
            $rootScope.NewRoom = {};
            $rootScope.CreatedStatus = false;
            $rootScope.EditedStatus = false;
            $rootScope.IsEdit = false;
        };

        $rootScope.OpenProfileModal = function () {

            $rootScope.EditProfile();

            $('#profileModal').modal({
                backdrop: 'static',
                keyboard: true
            });
        };

        $rootScope.CloseProfileModal = function () {
            $('#profileModal').modal('hide');
        };

        $rootScope.GetToChat = function (userId) {

            if ($rootScope.SelectedUser.UserId === $rootScope.CurrentUser.UserId) {
                bootbox.alert("Select an User other than you, to Converse with!");
                return;
            }

            if ($rootScope.IsValid(userId)) {

                var options = {
                    url: '/chat/GetConversationwithUser?UserId=' + userId,
                    method: 'GET',
                    datatype: 'json',
                    async: true
                };

                $http(options).then(function mySuccess(response) {
                    if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                        $location.path('/Chat/MyChats/' + response.data.ChatRoomId);
                    }
                    else {
                        console.log("Error Occurred");
                    }
                }, function errorCallBack(response) {
                    console.log(response);
                });
            }
            else {
                bootbox.alert('Invalid User!');
            }
            $rootScope.CloseUserModal();
        };

        $rootScope.GetToRoom = function () {

            if ($rootScope.SelectedRoom.IsBlocked) {
                bootbox.alert("You've been blocked to enter this Arena!");
                return;
            }

            if ($rootScope.IsValid($rootScope.SelectedRoom.ChatRoomName)) {
                if ($rootScope.SelectedRoom.NeedPassword && !$rootScope.IsValid($rootScope.SelectedRoom.Password)) {
                    bootbox.alert('Please enter Room Password!');
                    return;
                } else if ($rootScope.SelectedRoom.NeedPassword && $rootScope.IsValid($rootScope.SelectedRoom.Password)) {
                    $rootScope.ValidatePassword();
                }
                else if ($rootScope.SelectedRoom.NeedPassword === false) {
                    if ($rootScope.SelectedRoom.AlreadyMember === false) {
                        $rootScope.CheckUserJoinChatRoom();
                    }
                    else {
                        $location.path('/ChatRoom/' + $rootScope.SelectedRoom.ChatRoomName);
                    }
                }
            }
            else {
                bootbox.alert('Invalid Chat Room!');
            }

            $rootScope.CloseRoomModal();
        };

        $rootScope.ValidatePassword = function () {

            var data = {
                password: {
                    Content: $rootScope.SelectedRoom.Password
                }
            };

            var options = {
                url: '/Chat/ValidatePasswordById?ChatRoomId=' + $rootScope.SelectedRoom.Id,
                method: 'POST',
                data: data,
                datatype: 'json',
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    if (response.data.Validation) {
                        $rootScope.SelectedRoom.NeedPassword = false;
                        $rootScope.CloseRoomModal();
                        $location.path('/ChatRoom/' + $rootScope.SelectedRoom.ChatRoomName);
                    }
                    else {
                        bootbox.alert("Invalid Password!");
                        $rootScope.SelectRoom($rootScope.SelectedRoom);
                    }
                }
                else if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Failure") {
                    bootbox.alert(response.data.responseText);
                    $rootScope.SelectRoom($rootScope.SelectedRoom);
                }
                else {
                    bootbox.alert("Error Occurred");
                    $rootScope.SelectRoom($rootScope.SelectedRoom);
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                bootbox.alert("Error Occurred");
                $rootScope.SelectRoom($rootScope.SelectedRoom);
            });
        };

        $rootScope.CheckUserJoinChatRoom = function () {

            var options = {
                url: '/Chat/CheckUserJoinChatRoom?ChatRoomId=' + $rootScope.SelectedRoom.Id,
                method: 'GET',
                datatype: 'json',
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    if (response.data.Validation) {
                        $rootScope.CloseRoomModal();
                        $location.path('/ChatRoom/' + $rootScope.SelectedRoom.ChatRoomName);
                    }
                }
                else if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Failure") {
                    bootbox.alert(response.data.responseText);
                    $rootScope.SelectRoom($rootScope.SelectedRoom);
                }
                else {
                    bootbox.alert("Error Occurred");
                    $rootScope.SelectRoom($rootScope.SelectedRoom);
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                bootbox.alert("Error Occurred");
                $rootScope.SelectRoom($rootScope.SelectedRoom);
            });
        };

        $rootScope.GetRoomDetails = function () {

            var options = {
                url: '/Chat/GetChatRoomDetailsByName?ChatRoomName=' + $rootScope.ChatRoomName,
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $rootScope.SelectedRoom = response.data.ChatRoomDetails;

                    if ($rootScope.SelectedRoom.RoomOwner || (!$rootScope.SelectedRoom.IsBlocked && $rootScope.SelectedRoom.AlreadyMember)) {
                        $rootScope.GetToRoom();
                    }
                    else {
                        $rootScope.OpenRoomModal();
                    }
                }
                else if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Failure") {
                    bootbox.alert(response.data.responseText);
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                bootbox.alert("Error Occurred");
            });
        };

        $rootScope.GetRoomDetailsById = function (roomId) {
            var options = {
                url: '/Chat/GetChatRoomDetailsById?ChatRoomId=' + roomId,
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $rootScope.SelectedRoom = response.data.ChatRoomDetails;

                    $rootScope.OpenRoomModal();
                }
                else if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Failure") {
                    bootbox.alert(response.data.responseText);
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                bootbox.alert("Error Occurred");
            });
        }

        $rootScope.GetUserDetails = function (userId) {

            var options = {
                url: '/Chat/GetUserDetailsById?UserId=' + userId,
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $rootScope.SelectedUser = response.data.UserDetails;
                    $rootScope.ResetUserModal();
                    $rootScope.OpenUserModal();
                }
                else if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Failure") {
                    bootbox.alert(response.data.responseText);
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                bootbox.alert("Error Occurred");
            });
        };

        $rootScope.notificationCheckInitialize = function () {
            console.log($rootScope.NotificationChecker);
            if (!$rootScope.IsValid($rootScope.NotificationChecker)) {
                $rootScope.NotificationChecker = window.setInterval(checkNotification, 30000);
            }
        };

        $rootScope.notificationCheckInitialize();

        $rootScope.UpdateActive = function () {
            if ($rootScope.IsActive >= 2) {

                $rootScope.ProfileDetailsCheckup();

                var options = {
                    url: '/Home/UpdateUserActiveStatus',
                    method: 'GET',
                    headers: { 'Content-Type': 'json' },
                    async: true,
                    silent: true
                };

                $http(options).then(function mySuccess(response) {
                    $rootScope.IsActive = 0;
                    if (response.status === 200 && response.data !== null && response.data !== undefined
                        && response.data.status === "Success") {
                    }
                    else {
                        console.log("Error Occurred");
                    }
                }, function errorCallBack(response) {
                    $rootScope.IsActive = 0;
                    console.log("Error Occurred");
                });
            }
            else {
                $rootScope.IsActive++;
            }
        }

        function checkNotification() {

            $rootScope.UpdateActive();

            var options = {
                url: '/Home/GetNotifications',
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: true,
                silent: true
            };

            $http(options).then(function mySuccess(response) {
                //$rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {

                    $rootScope.NotificationMessages = [];
                    $rootScope.NotificationMessages.push('You have ' + response.data.NewMessageCount + ' unread message(s) from ' + response.data.ChatsCount + ' Conversation(s).');

                    $rootScope.TaggedChats = response.data.TaggedChats;

                    //$rootScope.NewNotifications++;
                    if (response.data.NewMessageCount > $rootScope.NewNotifications) {
                        $rootScope.NewNotifications = response.data.NewMessageCount;

                        var notification = document.getElementById('audNotification');
                        notification.play();
                        //const audNotification = new Audio('/content/audios/notification.wav');
                        //audNotification.play();
                    }
                    else if (response.data.NewMessageCount === 0) {
                        $rootScope.NewNotifications = response.data.NewMessageCount;
                    }
                }
                else {
                    console.log("Error Occurred");
                }
            }, function errorCallBack(response) {
                console.log("Error Occurred");
            });
        }

        $rootScope.CheckNotification = function () {
            checkNotification();
        };

        $rootScope.CheckNotification();

        $rootScope.ClearNotification = function () {
            var options = {
                url: '/Home/ClearNotifications',
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: true,
                silent: true
            };

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {

                    $rootScope.NewNotifications = 0;
                    $rootScope.NotificationMessages = [];
                }
                else {
                    console.log("Error Occurred");
                }
            }, function errorCallBack(response) {
                console.log("Error Occurred");
            });
        };

        $rootScope.CopyToClipboard = function (value) {
            var $temp = $("<input>");
            $("body").append($temp);
            $temp.val(value).select();
            document.execCommand("copy");
            $temp.remove();

            bootbox.alert('Link Copied!');
        };

        $rootScope.CopyNewRoomLink = function () {
            var _link = 'https://www.matesup.com/cr/' + $rootScope.NewRoom.ChatRoomName;

            $rootScope.CopyToClipboard(_link);
            //bootbox.alert('Link Copied!');
        };

        $rootScope.GotoNewRoom = function () {
            $rootScope.ChatRoomName = $rootScope.NewRoom.ChatRoomName;
            $rootScope.CloseNewRoomModal();
            $rootScope.GetRoomDetails();
        };

        $rootScope.GetLookupRoomType = function () {

            var options = {
                url: '/api/Common/GetLookupRoomType',
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200) {
                    $rootScope.LookupRoomType = response.data;

                    $rootScope.RoomType = $scope.LookupRoomType[0];
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log(response);
            });
        };

        $rootScope.GetLookupRoomPrivacy = function () {

            var options = {
                url: '/api/Common/GetLookupRoomPrivacy',
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200) {
                    $rootScope.LookupRoomPrivacy = response.data;

                    $rootScope.RoomPrivacy = $scope.LookupRoomPrivacy[0];
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log(response);
            });
        };

        $rootScope.GetLookupRoomType();
        $rootScope.GetLookupRoomPrivacy();

        $rootScope.CreateNewChatRoom = function () {

            $rootScope.CreatedStatus = false;
            $rootScope.EditedStatus = false;

            var newChatRoomDetails = $rootScope.NewRoom;

            var regPattern = '^[a-zA-Z0-9]*$';

            if ($rootScope.NewRoom.ChatRoomName === null || $rootScope.NewRoom.ChatRoomName === undefined) {
                bootbox.alert('Please enter a Chat Room Name');
                return;
            }

            if (!$rootScope.NewRoom.ChatRoomName.match(regPattern)) {
                bootbox.alert('Please check Chat Room Name');
                return;
            }

            if ($rootScope.RoomType.NeedPassword && (newChatRoomDetails.Password == null || newChatRoomDetails.Password == undefined || newChatRoomDetails.Password == '')) {
                bootbox.alert('Please Enter a Password');
                return;
            }

            var data = {
                NewChatRoom: {
                    ChatRoomId: $rootScope.IsEdit === true ? newChatRoomDetails.ChatRoomId : 0,
                    ChatRoomName: newChatRoomDetails.ChatRoomName,
                    Description: newChatRoomDetails.Description,
                    Password: newChatRoomDetails.Password,
                    ChatRoomPrivacy: $scope.RoomPrivacy.Id,
                    ChatRoomType: $scope.RoomType.Id
                }
            };

            var options = {
                url: '/Chat/NewChatRoom',
                method: 'POST',
                data: data,
                datatype: 'json',
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data.status === "Success") {
                    console.log($rootScope.CreatedStatus);
                    if ($rootScope.IsEdit === false) {
                        $rootScope.CreatedStatus = true;
                        console.log($rootScope.CreatedStatus);
                    }
                    else {
                        $rootScope.EditedStatus = true;
                    }
                    bootbox.alert(response.data.responseText);
                }
                else if (response.status === 200) {
                    bootbox.alert(response.data.responseText);
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log(response);
            });
        };

        $rootScope.RoomTypeInfo = function () {

            $rootScope.ResetInfoModal();

            var content = 'Room Types: <ul>';

            $.each($scope.LookupRoomType, function (index, value) {
                content += '<li>' + value.ChatRoomType + ' - ' + value.Description + '</li>';
            });
            content += '</ul>';

            $rootScope.InfoModalBody = content;

            $rootScope.OpenInfoModal();
        };

        $rootScope.RoomPrivacyInfo = function () {

            $rootScope.ResetInfoModal();

            var content = 'Room Privacy: <ul>';

            $.each($scope.LookupRoomPrivacy, function (index, value) {
                content += '<li>' + value.ChatRoomPrivacy + ' - ' + value.Description + '</li>';
            });
            content += '</ul>';

            $rootScope.InfoModalBody = content;

            $rootScope.OpenInfoModal();
        };

        $rootScope.GoToTaggedChat = function (ChatRoomId) {
            $rootScope.CloseNotificationModal();
            $location.path('/Chat/MyChats/' + ChatRoomId);
        };

        $rootScope.UserFollow = function (UserId) {

            if (UserId === $rootScope.CurrentUser.UserId) {
                return;
            }

            $rootScope.IsLoading++;

            var options = {
                url: '/Locker/FollowUser?UserId=' + UserId,
                method: 'GET',
                headers: { 'Content-Type': 'json' }
            };

            $http(options).then(function mySuccess(response) {

                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $rootScope.SelectedUser.IsFollowing = true;
                    $rootScope.SelectedUser.Followers++;
                }
                else {
                    console.log("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log("Error Occurred");
            });
        }

        $rootScope.UserUnfollow = function (UserId) {

            if (UserId === $rootScope.CurrentUser.UserId) {
                return;
            }

            $rootScope.IsLoading++;

            var options = {
                url: '/Locker/UnFollowUser?UserId=' + UserId,
                method: 'GET',
                headers: { 'Content-Type': 'json' }
            };

            $http(options).then(function mySuccess(response) {

                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $rootScope.SelectedUser.IsFollowing = false;
                    $rootScope.SelectedUser.Followers--;
                }
                else {
                    console.log("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log("Error Occurred");
            });
        }

        $rootScope.EditProfile = function () {

            if (!$rootScope.IsValid($rootScope.ModalLookupCountry)) {
                $rootScope.ModalLookupCountry = [];
            }
            if (!$rootScope.IsValid($rootScope.ModalLookupState)) {
                $rootScope.ModalLookupState = [];
            }
            if (!$rootScope.IsValid($rootScope.ModalLookupCity)) {
                $rootScope.ModalLookupCity = [];
            }
            $rootScope.ModalSelectedFile;

            $rootScope.ModalGetLookupCountry();

            if ($scope.ModalSelectedCountry !== null && $scope.ModalSelectedCountry !== undefined) {
                $rootScope.ModalGetLookupState($scope.ModalSelectedCountry.ID);
            }
            if ($scope.ModalSelectedState !== null && $scope.ModalSelectedState !== undefined) {
                $rootScope.ModalGetLookupCity($scope.ModalSelectedState.ID);
            }
        }

        $rootScope.ModalGetLookupCountry = function () {

            var options = {
                url: '/api/Common/GetLookupCountry',
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: false
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200) {
                    $rootScope.ModalLookupCountry = response.data;
                    if ($scope.ModalSelectedCountry === null || $scope.ModalSelectedCountry === undefined) {
                        
                    }
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log(response);
            });
        };

        $rootScope.ModalGetLookupState = function (countryId) {

            if (countryId === null || countryId === undefined) {
                return;
            }

            console.log($scope.ModalSelectedCountry);

            var options = {
                url: '/api/Common/GetLookupState?CountryId=' + countryId,
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: false
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200) {
                    $rootScope.ModalLookupState = response.data;

                    var _states = [];

                    if ($scope.ModalSelectedState !== null && $scope.ModalSelectedState !== undefined) {
                        _states = $rootScope.ModalLookupState.filter(function (item) {
                            return item.ID === $scope.ModalSelectedState.ID;
                        });
                    }

                    if ($scope.ModalSelectedState === null || $scope.ModalSelectedState === undefined
                        || _states.length === 0) {
                        //$scope.SelectedState = $scope.LookupState[0];
                        $rootScope.ModalGetLookupCity(0);
                    }
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log(response);
            });
        };

        $rootScope.ModalGetLookupCity = function (StateId) {

            if (StateId === null || StateId === undefined) {
                return;
            }

            console.log($scope.ModalSelectedState);

            var options = {
                url: '/api/Common/GetLookupCity?StateId=' + StateId,
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: false
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200) {
                    $rootScope.ModalLookupCity = response.data;

                    var _cities = [];

                    if ($scope.ModalSelectedCity !== null && $scope.ModalSelectedCity !== undefined) {
                        _cities = $scope.ModalLookupCity.filter(function (item) {
                            return item.ID === $scope.ModalSelectedCity.ID;
                        });
                    }

                    if ($scope.ModalSelectedCity === null || $scope.ModalSelectedCity === undefined
                        || _cities.length === 0) {
                        //$scope.SelectedCity = $scope.LookupCity[0];
                    }
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log(response);
            });
        };

        $rootScope.ModalSaveProfileDetails = function () {

            var userProfile = {
                UserId: $rootScope.CurrentUser.UserId,
                FirstName: $rootScope.CurrentUser.UserProfile.FirstName,
                LastName: $rootScope.CurrentUser.UserProfile.LastName,
                NickName: $rootScope.CurrentUser.UserProfile.NickName,
                DOB: $rootScope.ModalDOBDatePicker.date().format(),
                Gender: parseInt($rootScope.CurrentUser.UserProfile.Gender),
                Description: $rootScope.CurrentUser.UserProfile.Description
            };

            if ($scope.ModalSelectedCountry !== null && $scope.ModalSelectedCountry !== undefined) {
                userProfile.Country = $scope.ModalSelectedCountry.ID;
            }

            if ($scope.ModalSelectedState !== null && $scope.ModalSelectedState !== undefined) {
                userProfile.State = $scope.ModalSelectedState.ID;
            }

            if ($scope.ModalSelectedCity !== null && $scope.ModalSelectedCity !== undefined) {
                userProfile.City = $scope.ModalSelectedCity.ID;
            }

            var data = {
                UserProfile: userProfile
            };

            var options = {
                url: '/Locker/SaveProfileDetails',
                data: data,
                method: 'POST',
                datatype: 'json',
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {

                    $rootScope.GetUserContext();

                    $rootScope.CloseProfileModal();

                    bootbox.alert("Profile Details Saved Successfully!");
                }
                else if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Failure") {
                    bootbox.alert(response.data.responseText);
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log(response);
            });
        };

        $rootScope.ModalChangeProfilePic = function () {
            $('#ModalProfilePic').trigger('click');
        };

        $rootScope.ModalUploadProfilePic = function () {

            var formData = new FormData();
            var element = $('#ModalProfilePic');

            formData.append(element[0].files[0].name, element[0].files[0]);

            var options = {
                url: '/Locker/ProfilePicUpload',
                data: formData,
                method: 'POST',
                headers: { 'Content-Type': undefined },
                async: true
            };

            $rootScope.IsLoading++;
            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                    var v = Date.now().toString();
                    $rootScope.ModalProfilePicURL = '/Locker/GetProfilePic?v=' + v;
                    //$scope.Initialize();
                }
                else if (response.data !== null && response.data !== undefined && response.data.status === "Failure") {
                    bootbox.alert(response.data.responseText);
                }
                else {
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log(response);
            });
        };

        $rootScope.ProfileDetailsCheckup = function () {
            if (!$rootScope.IsValid($rootScope.CurrentUser.UserProfile.LookupCountry)
                || !$rootScope.IsValid($rootScope.CurrentUser.UserProfile.LookupState)
                || !$rootScope.IsValid($rootScope.CurrentUser.UserProfile.LookupCity)
                || !$rootScope.IsValid($rootScope.CurrentUser.UserProfile.Gender)) {
                $rootScope.EditProfile();

                $rootScope.OpenProfileModal();
            }
        };

        $rootScope.GetFollowers = function (UserId) {

            $rootScope.IsLoading++;

            var options = {
                url: '/Locker/GetFollowers?UserId=' + UserId,
                method: 'GET',
                headers: { 'Content-Type': 'json' }
            };

            $http(options).then(function mySuccess(response) {
                
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $rootScope.userFollowersList = response.data.Followers;
                }
                else {
                    console.log("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log("Error Occurred");
            });
        };

        $rootScope.GetFollowings = function (UserId) {

            $rootScope.IsLoading++;

            var options = {
                url: '/Locker/GetFollowings?UserId=' + UserId,
                method: 'GET',
                headers: { 'Content-Type': 'json' }
            };

            $http(options).then(function mySuccess(response) {
                
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $rootScope.userFollowingsList = response.data.Followings;
                }
                else {
                    console.log("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log("Error Occurred");
            });
        };

        $rootScope.GetUserChatRooms = function (UserId) {

            $rootScope.IsLoading++;

            var options = {
                url: '/Chat/GetUserChatRoomsList?UserId=' + UserId + '&Paging=' + 20,
                method: 'GET',
                headers: { 'Content-Type': 'json' }
            };

            $http(options).then(function mySuccess(response) {

                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $rootScope.UserChatRoomsList = response.data.Rooms;
                    console.log($rootScope.UserChatRoomsList);
                }
                else {
                    console.log("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                console.log("Error Occurred");
            });
        };

        $rootScope.EditRoomDetails = function (roomDetails) {
            $rootScope.ResetNewRoomModal();
            $rootScope.IsEdit = true;
            $rootScope.NewRoom = roomDetails;

            $rootScope.NewRoom.ChatRoomId = roomDetails.Id;
            $rootScope.RoomType = roomDetails.RoomType;
            $rootScope.RoomPrivacy = roomDetails.RoomPrivacy;

            var _type = [];
            var _privacy = [];

            if ($rootScope.IsValid(roomDetails.RoomType) && roomDetails.RoomType > 0
                    && $rootScope.IsValid($rootScope.LookupRoomType) && $rootScope.LookupRoomType.length > 0) {
                _type = $rootScope.LookupRoomType.filter(function (item) {
                    return item.Id === roomDetails.RoomType;
                });

                if (_type.length > 0) {
                    $rootScope.RoomType = _type[0];
                }
            }

            if ($rootScope.IsValid(roomDetails.RoomPrivacy) && roomDetails.RoomPrivacy > 0
                    && $rootScope.IsValid($rootScope.LookupRoomPrivacy) && $rootScope.LookupRoomPrivacy.length > 0) {
                _privacy = $rootScope.LookupRoomPrivacy.filter(function (item) {
                    return item.Id === roomDetails.RoomPrivacy;
                });

                if (_privacy.length > 0) {
                    $rootScope.RoomPrivacy = _privacy[0];
                }
            }

            $rootScope.OpenNewRoomModal();
        };

        $rootScope.UserInfo = function () {

            $rootScope.ResetInfoModal();

            var content = 'User Info Symbols: <ul>';
            content += '<li><span class="text-info fa fa-neuter"></span> - Gender</li>';
            content += '<li><span class="text-info fa fa-check-circle"></span> - Verified Profile</li>';
            content += '<li><span class="text-success fa fa-circle"></span> - Online</li>';
            content += '<li><span class="text-success fa fa-circle-o"></span> - Offline</li>';
            content += '</ul>';

            $rootScope.InfoModalBody = content;

            $rootScope.OpenInfoModal();
        };

        $rootScope.RoomInfo = function () {

            $rootScope.ResetInfoModal();

            var content = 'Arena Info Symbols: <ul>';
            content += '<li><span class="fa fa-lock"></span> - Password Protected Arena</li>';
            content += '<li><span class="badge badge-info">#/#</span> - Active Users / Total Users</li>';
            content += '</ul>';

            $rootScope.InfoModalBody = content;

            $rootScope.OpenInfoModal();

        };
    }
]);

app.controller("ArenaController", ['$scope', '$rootScope', '$http', '$sce', ArenaController]);
app.controller("MyChatsController", ['$scope', '$rootScope', '$http', '$sce', '$routeParams', '$location', MyChatsController]);
app.controller("ChatRoomController", ['$scope', '$rootScope', '$http', '$sce', '$routeParams', '$location', ChatRoomController]);
app.controller("LockerController", ['$scope', '$rootScope', '$http', '$sce', LockerController]);
app.controller("MyRoomsController", ['$scope', '$rootScope', '$http', '$sce', '$routeParams', '$location', MyRoomsController]);
app.controller("SearchController", ['$scope', '$rootScope', '$http', '$sce', '$routeParams', '$location', SearchController]);