var ArenaController = function ($scope, $rootScope, $http) {

    $scope.Initialize = function () {

        $rootScope.IsLoading = 0;
        $scope.NewMessage = '';

        $scope.UserAccess = {};

        $scope.FullyScrolled = false;
        $scope.IsLoadingMore = false;

        $scope.showMyRoomsList = true;
        $scope.showActiveUsersList = true;
        $scope.activeusersfilter = false;

        $scope.usersfilter = { Gender: "0" };

        var status = $rootScope.ChatRoomRedirect();
        if (status === false) {
            $scope.LoadArena();
        }
        else {
            $rootScope.ClearChatRoomRedirect();
            setTimeout(function () {
                $scope.LoadArena();
            }, 30000);
        }
    };

    $scope.LoadArena = function () {
        $rootScope.SelectedUser = {};
        $rootScope.SelectedRoom = {};
        $scope.ActiveUsersList = [];
        $scope.MyRoomsList = [];

        $scope.ArenaAccess = {};

        $scope.GetArenaAccess();

        $rootScope.ClearChatRoomRedirect();
        $scope.GetActiveUsersList();
        $scope.GetMyRoomsList();
        $scope.GetTrendingRoomsList();
        $scope.GetArenaMessages();
        $scope.GetArenaAnnouncements();

        $scope.options = true;
        $scope.chatwindow = !$scope.options;

        $scope.showRoomMegaphoneBox();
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

    $scope.GetActiveUsersList = function () {

        var options = {
            url: '/Home/GetActiveUsersList?Gender=' + $scope.usersfilter.Gender,
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        //$rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            //$rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                $scope.ActiveUsersList = JSON.parse(response.data.ActiveUsers);
            }
            else if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Failure") {
                bootbox.alert(response.data.responseText);
            }
            else {
                bootbox.alert("Error Occurred");
            }
        }, function errorCallBack(response) {
            //$rootScope.IsLoading--;
            bootbox.alert("Error Occurred");
        });
    };

    $scope.GetMyRoomsList = function () {

        var options = {
            url: '/Home/GetMyChatRooms',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        //$rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            //$rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                $scope.MyRoomsList = JSON.parse(response.data.MyRooms);
                console.log($scope.MyRoomsList);
            }
            else if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Failure") {
                bootbox.alert(response.data.responseText);
            }
            else {
                bootbox.alert("Error Occurred");
            }
        }, function errorCallBack(response) {
            //$rootScope.IsLoading--;
            bootbox.alert("Error Occurred");
        });
    };

    $scope.GetArenaMessages = function () {
        $scope.ArenaMessagesList = [];
        $scope.FullyScrolled = false;
        $scope.IsLoadingMore = false;

        var options = {
            url: '/Home/GetArenaMessages?Paging=0',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        $rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            $rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                $scope.ArenaMessagesList = JSON.parse(response.data.Messages);
                console.log($scope.ArenaMessagesList);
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

    $scope.GetArenaAnnouncements = function () {
        $scope.ArenaAnnouncements = [];
        $scope.AnnFullyScrolled = false;
        $scope.AnnIsLoadingMore = false;

        var options = {
            url: '/Home/GetArenaAnnouncements?Paging=0',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        //$rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            //$rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                $scope.ArenaAnnouncements = JSON.parse(response.data.Announcements);
            }
            else if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Failure") {
                bootbox.alert(response.data.responseText);
            }
            else {
                bootbox.alert("Error Occurred");
            }
        }, function errorCallBack(response) {
            //$rootScope.IsLoading--;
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
            Message: { Message: $scope.NewMessage }
        };

        var options = {
            url: '/Home/ArenaMessage',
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
            else if (response.data !== null && response.data !== undefined && response.data.status === "Failure") {
                bootbox.alert(response.data.responseText);
            }
            else {
                bootbox.alert("Error Occurred");
            }
        }, function errorCallBack(response) {
            bootbox.alert("Error Occurred");
        });
    };

    $scope.LoadMoreMessages = function () {

        if (!$scope.IsLoadingMore && !$scope.FullyScrolled && $scope.ArenaMessagesList !== null && $scope.ArenaMessagesList !== undefined && $scope.ArenaMessagesList.length > 0) {
            $scope.IsLoadingMore = true;

            var last = $scope.ArenaMessagesList.length;

            var options = {
                url: '/Home/GetArenaMessages?Paging=' + last,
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
                            $scope.ArenaMessagesList.push(messages[i]);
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

        if (!$scope.AnnIsLoadingMore && !$scope.AnnFullyScrolled && $scope.ArenaAnnouncements !== null && $scope.ArenaAnnouncements !== undefined && $scope.ArenaAnnouncements.length > 0) {
            $scope.AnnIsLoadingMore = true;

            var last = $scope.ArenaAnnouncements.length;

            var options = {
                url: '/Home/GetArenaAnnouncements?Paging=' + last,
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
                            $scope.ArenaAnnouncements.push(messages[i]);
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

        $scope.GetActiveUsersList();
        $scope.GetMyRoomsList();
        $scope.AppendNewAnnouncements();

        if ($scope.ArenaMessagesList !== null && $scope.ArenaMessagesList !== undefined && $scope.ArenaMessagesList.length > 0) {

            var last = $scope.ArenaMessagesList[0].Id;

            if ($rootScope.IsValid(last)) {

                var options = {
                    url: '/Home/GetNewArenaMessages?last=' + last,
                    method: 'GET',
                    datatype: 'json',
                    async: true,
                    silent: true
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
                                $scope.ArenaMessagesList.unshift(messages[i]);
                            }
                            console.log($scope.ArenaMessagesList);
                        }
                    }
                    else {
                        //$rootScope.IsLoading--;
                        console.log("Error Occurred");
                    }
                }, function errorCallBack(response) {
                    //$rootScope.IsLoading--;
                    console.log(response);
                });
            }
            else {
                $scope.GetArenaMessages();
            }
        }
        else {
            $scope.GetArenaMessages();
        }
    };

    $scope.AppendNewMessages = function () {
        AppendNewMessages();
    }

    $scope.AppendNewAnnouncements = function () {
        if ($scope.ArenaAnnouncements !== null && $scope.ArenaAnnouncements !== undefined && $scope.ArenaAnnouncements.length > 0) {

            var last = $scope.ArenaAnnouncements[0].Id;

            if ($rootScope.IsValid(last)) {

                var options = {
                    url: '/Home/GetNewArenaAnnouncements?last=' + last,
                    method: 'GET',
                    datatype: 'json',
                    async: true,
                    silent: true
                };

                //$rootScope.IsLoading++;
                $http(options).then(function mySuccess(response) {
                    //$rootScope.IsLoading--;
                    if (response.status === 200 && response.data !== null && response.data !== undefined && response.data.status === "Success") {
                        $scope.AnnIsLoadingMore = false;

                        var messages = JSON.parse(response.data.Announcements);

                        if (messages !== null && messages !== undefined && messages.length > 0) {
                            for (var i = 0; i < messages.length; i++) {
                                $scope.ArenaAnnouncements.unshift(messages[i]);
                            }
                        }
                    }
                }, function errorCallBack(response) {
                    //$rootScope.IsLoading--;
                });
            }
            else {
                $scope.GetArenaAnnouncements();
            }
        }
        else {
            $scope.GetArenaAnnouncements();
        }
    }

    $scope.checkNewMessages = function () {
        if ($rootScope.IsValid($rootScope.NewMessagesChecker)) {
            window.clearInterval($rootScope.NewMessagesChecker);

            $rootScope.NewMessagesChecker = null;
        }

        $rootScope.NewMessagesChecker = window.setInterval(AppendNewMessages, 30000);
    };

    if (!$rootScope.ChatRoomRedirect()) {
        $scope.checkNewMessages();
    }

    $scope.ClearArenaMessages = function () {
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
                        url: '/Home/ClearArenaMessages',
                        method: 'GET',
                        datatype: 'json',
                        async: true
                    };

                    $http(options).then(function mySuccess(response) {
                        if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                            $scope.GetArenaMessages();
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

    $scope.ClearArenaAnnouncements = function () {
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
                        url: '/Home/ClearArenaAnnouncements',
                        method: 'GET',
                        datatype: 'json',
                        async: true
                    };

                    $http(options).then(function mySuccess(response) {
                        if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                            $scope.GetArenaAnnouncements();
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

    $scope.GetMembersList = function () {

        if ($scope.showroommembers) {
            $scope.MembersList = [];

            var options = {
                url: '/Home/GetArenaMembers',
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: true
            };

            $rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $scope.MembersList = JSON.parse(response.data.Members);
                    //console.log($scope.MembersList);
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

    $scope.toggleTabs = function () {
        $scope.chatwindow = $scope.options;
        $scope.options = !$scope.chatwindow;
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

        $scope.GetMembersList();
    }

    $scope.showRoomActionsBox = function () {
        $scope.hideMessageTabs();
        $scope.showroomactions = true;
    }

    $scope.showRoomMegaphoneBox = function () {
        $scope.hideMessageTabs();
        $scope.showroommegaphone = true;
    }

    $scope.GetArenaAccess = function () {
            var options = {
                url: '/Chat/GetChatRoomDetailsById?ChatRoomId=' + 1,
                method: 'GET',
                headers: { 'Content-Type': 'json' },
                async: true
            };

            //$rootScope.IsLoading++;

            $http(options).then(function mySuccess(response) {
                //$rootScope.IsLoading--;
                if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Success") {
                    $scope.ArenaAccess = response.data.ChatRoomDetails;
                }
                else if (response.status === 200 && response.data !== null && response.data !== undefined
                    && response.data.status === "Failure") {
                }
                else {
                    
                }
            }, function errorCallBack(response) {
                //$rootScope.IsLoading--;
            });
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
                            $scope.GetMembersList();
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
            callback: function (result) {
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
                            $scope.GetMembersList();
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

    $scope.GetTrendingRoomsList = function () {
        var options = {
            url: '/Chat/GetTrendingChatRooms',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        $rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            $rootScope.IsLoading--;
            if (response.status === 200 && response.data !== undefined && response.data.status === "Success") {
                $scope.TrendingRoomsList = response.data.PublicChatRooms;
            }
            else {
                bootbox.alert("Error Occurred");
            }
        }, function errorCallBack(response) {
            $rootScope.IsLoading--;
            console.log(response);
        });
    };
};