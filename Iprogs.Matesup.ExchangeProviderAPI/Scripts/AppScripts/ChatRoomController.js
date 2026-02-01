var ChatRoomController = function ($scope, $rootScope, $http, $sce, $routeParams, $location) {

    $scope.NewMessage = '';

    $scope.Initialize = function () {

        $rootScope.IsLoading = 0;

        $scope.RoomMembers = [];

        $scope.FullyScrolled = false;
        $scope.IsLoadingMore = false;

        if ($rootScope.IsValid($rootScope.SelectedRoom.ChatRoomName)) {
            $scope.GetRoomMembers();
            $scope.GetChatRoomMessages();
            $scope.GetChatRoomAnnouncements();

            $scope.showRoomMegaphoneBox();
            $scope.UpdateRoomDetailsById($rootScope.SelectedRoom.Id);
            return;
        }

        $location.path('/Home/Arena');
    };

    $scope.messagBoxOptions = {
        toolbar: [
            // [groupName, [list of button]]
            ['style', ['bold', 'italic', 'underline', 'clear']],
            ['color', ['color']],
            ['insert', ['picture', 'link']]
        ],
        placeholder: 'Enter your Message here...',
        minHeight: 100,
        height: 100,
        maxHeight: 200,
        hint: {
            match: /:([\-+\w]+)$/,
            search: function (keyword, callback) {
                callback($.grep(emojis, function (item) {
                    return item.indexOf(keyword) === 0;
                }));
            },
            template: function (item) {
                var content = emojiUrls[item];
                return '<img src="' + content + '" width="20" /> :' + item + ':';
            },
            content: function (item) {
                var url = emojiUrls[item];
                if (url) {
                    return $('<img />').attr('src', url).css('width', 20)[0];
                }
                return '';
            }
        }
    };

    $scope.GetRoomMembers = function () {

        var options = {
            url: '/Chat/GetChatRoomMembers?ChatRoomId=' + $rootScope.SelectedRoom.Id,
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        $rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            $rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                $scope.RoomMembers = JSON.parse(response.data.Members);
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

    $scope.GetChatRoomMessages = function () {
        $scope.MessagesList = [];

        $scope.FullyScrolled = false;
        $scope.IsLoadingMore = false;

        var options = {
            url: '/Chat/GetChatRoomMessages?ChatRoomId=' + $rootScope.SelectedRoom.Id + '&Paging=0',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        //$rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            //$rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                $scope.MessagesList = JSON.parse(response.data.Messages);
            }
            else if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Failure") {
                bootbox.alert(response.data.responseText);
            }
            else {
            }
        }, function errorCallBack(response) {
            //$rootScope.IsLoading--;
            bootbox.alert("Error Occurred");
        });
    };

    $scope.GetChatRoomAnnouncements = function () {
        $scope.Announcements = [];
        $scope.AnnFullyScrolled = false;
        $scope.AnnIsLoadingMore = false;

        var options = {
            url: '/Chat/GetChatRoomAnnouncements?ChatRoomId=' + $rootScope.SelectedRoom.Id + '&Paging=0',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        $rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            $rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                $scope.Announcements = JSON.parse(response.data.Announcements);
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

    $scope.SendNewMessage = function () {

        var message = $scope.NewMessage;

        if (!$rootScope.IsValid(message)) {
            bootbox.alert('Please type a Message!');
            return;
        }

        var actualLength = message.length;

        var maxLength = parseInt('204800‬');

        if (actualLength === 0) {
            bootbox.alert('Please type a Message!');
            return;
        }

        if (actualLength > maxLength) {
            bootbox.alert('Content size exceeded the Limit!');
            return;
        }

        var data = {
            Message: {
                Message: $scope.NewMessage,
                ChatRoomId: $scope.SelectedRoom.Id
            }
        };

        var options = {
            url: '/chat/newmessage',
            data: data,
            method: 'POST',
            datatype: 'json',
            async: true
        };

        $http(options).then(function mySuccess(response) {
            if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                $scope.NewMessage = '';
                $scope.AppendNewMessages();
                $scope.showMessagesBox();
            }
            else if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Failure") {
                bootbox.alert(response.data.responseText);
            }
            else {
                bootbox.alert("Error Occurred");
            }
        }, function errorCallBack(response) {
            console.log(response);
        });
    };

    $scope.LoadMoreMessages = function () {

        if (!$scope.IsLoadingMore && !$scope.FullyScrolled && $scope.MessagesList !== null && $scope.MessagesList !== undefined && $scope.MessagesList.length > 0) {
            $scope.IsLoadingMore = true;

            var last = $scope.MessagesList.length;

            var options = {
                url: '/chat/GetChatRoomMessages?ChatRoomId=' + $rootScope.SelectedRoom.Id + '&Paging=' + last,
                method: 'GET',
                datatype: 'json',
                async: true
            };

            //$rootScope.IsLoading++;
            $http(options).then(function mySuccess(response) {
                if (response.status === 200 && response.data !== null && response.data !== undefined && response.data.status === "Success") {
                    //$rootScope.IsLoading--;
                    $scope.IsLoadingMore = false;

                    var messages = JSON.parse(response.data.Messages);

                    console.log(messages);

                    if (messages !== null && messages !== undefined && messages.length > 0) {
                        for (var i = 0; i < messages.length; i++) {
                            $scope.MessagesList.push(messages[i]);
                        }
                    }
                    else if (response.status === 200 && messages !== null && messages !== undefined && messages.length === 0) {
                        $scope.FullyScrolled = true;
                    }
                }
                else {
                    //$rootScope.IsLoading--;
                    $scope.IsLoadingMore = false;
                    console.log("Error Occurred");
                }
            }, function errorCallBack(response) {
                //$rootScope.IsLoading--;
                $scope.IsLoadingMore = false;
                console.log(response);
            });
        }
    };

    $scope.LoadMoreAnnoucements = function () {

        if (!$scope.AnnIsLoadingMore && !$scope.AnnFullyScrolled && $scope.Announcements !== null && $scope.Announcements !== undefined && $scope.Announcements.length > 0) {
            $scope.AnnIsLoadingMore = true;

            var last = $scope.Announcements.length;

            var options = {
                url: '/Chat/GetChatRoomAnnouncements?ChatRoomId=' + $rootScope.SelectedRoom.Id + '&Paging=' + last,
                method: 'GET',
                datatype: 'json',
                async: true
            };

            //$rootScope.IsLoading++;
            $http(options).then(function mySuccess(response) {
                if (response.status === 200 && response.data !== null && response.data !== undefined && response.data.status === "Success") {
                    //$rootScope.IsLoading--;
                    $scope.AnnIsLoadingMore = false;

                    var messages = JSON.parse(response.data.Announcements);

                    if (messages !== null && messages !== undefined && messages.length > 0) {
                        for (var i = 0; i < messages.length; i++) {
                            $scope.Announcements.push(messages[i]);
                        }
                    }
                    else if (response.status === 200 && messages !== null && messages !== undefined && messages.length === 0) {
                        $scope.AnnFullyScrolled = true;
                    }
                }
                else {
                    //$rootScope.IsLoading--;
                    $scope.AnnIsLoadingMore = false;
                }
            }, function errorCallBack(response) {
                //$rootScope.IsLoading--;
                $scope.AnnIsLoadingMore = false;
            });
        }
    };

    function AppendNewMessages() {
        $scope.AppendNewAnnouncements();

        if ($scope.MessagesList !== null && $scope.MessagesList !== undefined && $scope.MessagesList.length > 0) {

            var last = $scope.MessagesList[0].Id;

            if ($rootScope.IsValid(last)) {

                var options = {
                    url: '/chat/GetNewChatRoomMessages?ChatRoomId=' + $rootScope.SelectedRoom.Id + '&Last=' + last,
                    method: 'GET',
                    datatype: 'json',
                    async: true
                };

                $rootScope.IsLoading++;
                $http(options).then(function mySuccess(response) {
                    if (response.status === 200 && response.data !== null && response.data !== undefined && response.data.status === "Success") {
                        $rootScope.IsLoading--;
                        $scope.IsLoadingMore = false;

                        var messages = JSON.parse(response.data.Messages);

                        console.log(messages);

                        if (messages !== null && messages !== undefined && messages.length > 0) {
                            for (var i = 0; i < messages.length; i++) {
                                $scope.MessagesList.unshift(messages[i]);
                            }
                            console.log($scope.MessagesList);
                        }
                    }
                    else {
                        $rootScope.IsLoading--;
                        console.log("Error Occurred");
                    }
                }, function errorCallBack(response) {
                    $rootScope.IsLoading--;
                    console.log(response);
                });
            }
            else {
                $scope.GetChatRoomMessages();
            }
        }
        else {
            $scope.GetChatRoomMessages();
        }
    };

    $scope.AppendNewMessages = function () {
        AppendNewMessages();
    };

    $scope.AppendNewAnnouncements = function () {
        if ($scope.Announcements !== null && $scope.Announcements !== undefined && $scope.Announcements.length > 0) {

            var last = $scope.Announcements[0].Id;

            if ($rootScope.IsValid(last)) {

                var options = {
                    url: '/Chat/GetNewChatRoomAnnouncements?ChatRoomId=' + $rootScope.SelectedRoom.Id + '&last=' + last,
                    method: 'GET',
                    datatype: 'json',
                    async: true,
                    silent: true
                };

                $rootScope.IsLoading++;
                $http(options).then(function mySuccess(response) {
                    if (response.status === 200 && response.data !== null && response.data !== undefined && response.data.status === "Success") {
                        $rootScope.IsLoading--;
                        $scope.AnnIsLoadingMore = false;

                        var messages = JSON.parse(response.data.Announcements);

                        if (messages !== null && messages !== undefined && messages.length > 0) {
                            for (var i = 0; i < messages.length; i++) {
                                $scope.Announcements.unshift(messages[i]);
                            }
                        }
                    }
                    else {
                        $rootScope.IsLoading--;
                    }
                }, function errorCallBack(response) {
                    $rootScope.IsLoading--;
                });
            }
            else {
                $scope.GetChatRoomAnnouncements();
            }
        }
        else {
            $scope.GetChatRoomAnnouncements();
        }
    }

    $scope.checkNewMessages = function () {
        console.log($rootScope.NewMessagesChecker);
        if ($rootScope.IsValid($rootScope.NewMessagesChecker)) {
            window.clearInterval($rootScope.NewMessagesChecker);

            $rootScope.NewMessagesChecker = null;
        }

        $rootScope.NewMessagesChecker = window.setInterval(AppendNewMessages, 30000);
    };

    $scope.checkNewMessages();

    $scope.CopyCurrentRoomLink = function () {
        var _link = 'https://www.matesup.com/cr/' + $scope.SelectedRoom.ChatRoomName;

        $rootScope.CopyToClipboard(_link);
    }

    $scope.hideMessageTabs = function () {
        $scope.showmessages = false;
        $scope.showroommembers = false;
        $scope.showroomactions = false;
        $scope.showroommegaphone = false;
    }

    $scope.showMessagesBox = function () {
        $scope.hideMessageTabs();
        $scope.showmessages = true;
    }

    $scope.showRoomMembersBox = function () {
        $scope.hideMessageTabs();
        $scope.showroommembers = true;

        $scope.GetRoomMembers();
    }

    $scope.showRoomActionsBox = function () {
        $scope.hideMessageTabs();
        $scope.showroomactions = true;
    }

    $scope.showRoomMegaphoneBox = function () {
        $scope.hideMessageTabs();
        $scope.showroommegaphone = true;
    }

    $scope.ChatRoomBlockUser = function (UserId, ChatRoomId) {
        bootbox.confirm({
            message: "Sure to Block this User?",
            buttons: {
                confirm: {
                    label: 'Yes',
                    className: 'btn btn-sm btn-primary m-1'
                },
                cancel: {
                    label: 'NO',
                    className: 'btn btn-sm btn-primary m-1'
                }
            },
            callback: function (result) {
                if (result === true) {
                    var options = {
                        url: '/Chat/ChatRoomBlockUser?ChatRoomId=' + ChatRoomId + '&UserId=' + UserId,
                        method: 'GET',
                        headers: { 'Content-Type': 'json' },
                        async: true
                    };

                    $rootScope.IsLoading++;

                    $http(options).then(function mySuccess(response) {
                        $rootScope.IsLoading--;
                        if (response.status === 200 && response.data !== null && response.data !== undefined
                            && response.data.status === "Success") {
                            $scope.GetRoomMembers();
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
            }
        });
    };

    $scope.ChatRoomUnBlockUser = function (UserId, ChatRoomId) {
        bootbox.confirm({
            message: "Sure to Unblock this User?",
            buttons: {
                confirm: {
                    label: 'Yes',
                    className: 'btn btn-sm btn-primary m-1'
                },
                cancel: {
                    label: 'NO',
                    className: 'btn btn-sm btn-primary m-1'
                }
            },
            callback: function(result) {
                if (result === true) {
                    var options = {
                        url: '/Chat/ChatRoomUnBlockUser?ChatRoomId=' + ChatRoomId + '&UserId=' + UserId,
                        method: 'GET',
                        headers: { 'Content-Type': 'json' },
                        async: true
                    };

                    $rootScope.IsLoading++;

                    $http(options).then(function mySuccess(response) {
                        $rootScope.IsLoading--;
                        if (response.status === 200 && response.data !== null && response.data !== undefined
                            && response.data.status === "Success") {
                            $scope.GetRoomMembers();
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
            }
        });
    };

    $scope.ClearChatRoomMessages = function (ChatRoomId) {
        bootbox.confirm({
            message: "Sure to clear All Arena Messages?",
            buttons: {
                confirm: {
                    label: 'Yes',
                    className: 'btn btn-sm btn-primary m-1'
                },
                cancel: {
                    label: 'NO',
                    className: 'btn btn-sm btn-primary m-1'
                }
            },
            callback: function (result) {
                if (result === true) {
                    var options = {
                        url: '/Chat/ClearChatRoomMessages?ChatRoomId=' + ChatRoomId,
                        method: 'GET',
                        datatype: 'json',
                        async: true
                    };

                    $http(options).then(function mySuccess(response) {
                        if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                            $scope.GetChatRoomMessages();
                        }
                        else if (response.data !== null && response.data !== undefined && response.data.status === "Failure") {
                            bootbox.alert(response.data.responseText);
                        }
                        else {
                            bootbox.alert("Error Occurred");
                        }
                    }, function errorCallBack(response) {
                        bootbox.alert("Error Occurred");
                    });
                }
            }
        });
    };

    $scope.ClearChatRoomAnnouncements = function (ChatRoomId) {
        bootbox.confirm({
            message: "Sure to clear All Arena Announcements?",
            buttons: {
                confirm: {
                    label: 'Yes',
                    className: 'btn btn-sm btn-primary m-1'
                },
                cancel: {
                    label: 'NO',
                    className: 'btn btn-sm btn-primary m-1'
                }
            },
            callback: function (result) {
                if (result === true) {
                    var options = {
                        url: '/Chat/ClearChatRoomAnnouncements?ChatRoomId=' + ChatRoomId,
                        method: 'GET',
                        datatype: 'json',
                        async: true
                    };

                    $http(options).then(function mySuccess(response) {
                        if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                            $scope.GetChatRoomAnnouncements();
                        }
                        else if (response.data !== null && response.data !== undefined && response.data.status === "Failure") {
                            bootbox.alert(response.data.responseText);
                        }
                        else {
                            bootbox.alert("Error Occurred");
                        }
                    }, function errorCallBack(response) {
                        bootbox.alert("Error Occurred");
                    });
                }
            }
        });
    };

    $rootScope.UpdateRoomDetailsById = function (roomId) {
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
};