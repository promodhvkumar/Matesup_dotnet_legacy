var MyChatsController = function ($scope, $rootScope, $http, $sce, $routeParams, $location) {

    $scope.Initialize = function () {
        $scope.IsLoading = 0;
        $scope.NewMessage = '';
        $scope.searchTermMyChats = '';
        $scope.FullyScrolled = false;
        $scope.IsLoadingMore = false;
        $scope.ChatRoomMessagesList = [];
        $scope.MyChatsList = [];
        $scope.MyChatsListPaging = 20;
        
        if ($rootScope.IsValid($routeParams.ChatId)) {
            $scope.SelectedChatId = parseInt($routeParams.ChatId);
            $scope.ShowAllChatsBox();
        }
        else {
            $scope.SelectedChatId = 0;
            $scope.ShowAllChatsBox();
        }
        $scope.GetMyChatsList(false);
    };

    $scope.OpenChat = function (chatId) {

        $scope.FullyScrolled = false;
        $scope.IsLoadingMore = false;
        $scope.SelectedChatId = chatId;

        if ($rootScope.IsValid($scope.SelectedChatId) && $scope.SelectedChatId > 0
            && $rootScope.IsValid($scope.MyChatsList) && $scope.MyChatsList.length > 0) {
            var _chats = $scope.MyChatsList.filter(function (item) {
                return item.ChatRoomId === $scope.SelectedChatId;
            });

            if (_chats.length > 0) {
                $scope.SelectedChatId = _chats[0].ChatRoomId;
                $scope.SelectedChat = _chats[0];
            }
        }

        if ($rootScope.IsValid(chatId) && chatId > 0) {

            var options = {
                url: '/chat/GetPrivateChatRoomMessages?ChatRoomId=' + chatId + '&Paging=0',
                method: 'GET',
                datatype: 'json',
                async: true
            };

            $rootScope.IsLoading++;
            $http(options).then(function mySuccess(response) {
                $rootScope.IsLoading--;
                if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                    $scope.ChatRoomMessagesList = JSON.parse(response.data.Messages);
                    $scope.ShowChatWindowBox();
                }
                else if (response.data !== null && response.data !== undefined && response.data.status === "Failure") {
                    $scope.ChatRoomMessagesList = [];
                    bootbox.alert(response.data.responseText);
                }
                else {
                    $scope.ChatRoomMessagesList = [];
                    bootbox.alert("Error Occurred");
                }
            }, function errorCallBack(response) {
                $rootScope.IsLoading--;
                bootbox.alert("Error Occurred");
            });
        }
    };

    $scope.GetMyChatsList = function (refresh) {
        $scope.MyChatsList = [];

        var term = '';
        if ($rootScope.IsValid($scope.searchTermMyChats))
            term = $scope.searchTermMyChats;

        var options = {
            url: '/chat/GetMyConversations?paging=' + $scope.MyChatsListPaging +'&SearchTerm=' + term,
            method: 'GET',
            datatype: 'json',
            async: true
        };

        $http(options).then(function mySuccess(response) {
            if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                $scope.MyChatsList = JSON.parse(response.data.MyChatsList);

                if ($scope.SelectedChatId === null || $scope.SelectedChatId === undefined || isNaN($scope.SelectedChatId)
                    || $scope.SelectedChatId === 0) {
                    $scope.SelectedChatId = 0;

                    if ($scope.MyChatsList.length > 0) {
                        $scope.SelectedChatId = $scope.MyChatsList[0].UserId;
                        $scope.SelectedChat = $scope.MyChatsList[0];
                    }
                }

                if (!refresh) {
                    $scope.OpenChat($scope.SelectedChatId);
                }
            }
            else {
                console.log("Error Occurred");
            }
        }, function errorCallBack(response) {
            console.log(response);
        });
    };

    $scope.LoadMoreChatsList = function () {

        $scope.MyChatsListPaging += 20;

        var term = '';
        if ($rootScope.IsValid($scope.searchTermMyChats))
            term = $scope.searchTermMyChats;

        var options = {
            url: '/chat/GetMyConversations?paging=' + $scope.MyChatsListPaging + '&SearchTerm=' + term,
            method: 'GET',
            datatype: 'json',
            async: true
        };

        $http(options).then(function mySuccess(response) {
            if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                $scope.MyChatsList = JSON.parse(response.data.MyChatsList);
            }
            else {
                console.log("Error Occurred");
            }
        }, function errorCallBack(response) {
            console.log(response);
        });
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
                ChatRoomId: $scope.SelectedChatId
            }
        };

        var options = {
            url: '/chat/NewPrivateMessage',
            data: data,
            method: 'POST',
            datatype: 'json',
            async: true
        };

        $http(options).then(function mySuccess(response) {
            if (response.data !== null && response.data !== undefined && response.data.status === "Success") {
                $scope.NewMessage = '';
                $scope.AppendNewMessages();
            }
            else if (response.data !== null && response.data !== undefined && response.data.status === "Failure") {
                bootbox.alert(response.data.responseText);
            }
            else {
                console.log("Error Occurred");
            }
        }, function errorCallBack(response) {
            console.log(response);
        });
    };

    $scope.LoadMoreMessages = function () {

        if (!$scope.IsLoadingMore &&!$scope.FullyScrolled && $scope.ChatRoomMessagesList !== null && $scope.ChatRoomMessagesList !== undefined && $scope.ChatRoomMessagesList.length > 0) {
            $scope.IsLoadingMore = true;

            var last = $scope.ChatRoomMessagesList.length;

            var options = {
                url: '/chat/GetPrivateChatRoomMessages?ChatRoomId=' + $scope.SelectedChatId + '&Paging=' + last,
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
                            $scope.ChatRoomMessagesList.push(messages[i]);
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

    function AppendNewMessages() {

        $scope.GetMyChatsList(true);

        if ($scope.ChatRoomMessagesList !== null && $scope.ChatRoomMessagesList !== undefined && $scope.ChatRoomMessagesList.length > 0) {

            var last = $scope.ChatRoomMessagesList[0].Id;

            if ($rootScope.IsValid(last)) {

                var options = {
                    url: '/chat/GetNewPrivateChatRoomMessages?ChatRoomId=' + $scope.SelectedChatId + '&Last=' + last,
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

                        if (messages !== null && messages !== undefined && messages.length > 0) {
                            for (var i = 0; i < messages.length; i++) {
                                $scope.ChatRoomMessagesList.unshift(messages[i]);
                            }
                        }
                    }
                    else {
                        //$rootScope.IsLoading--;
                    }
                }, function errorCallBack(response) {
                    $rootScope.IsLoading--;
                });
            }
            else {
                //$scope.OpenChat($scope.SelectedChatId);
            }
        }
        else {
            //$scope.OpenChat($scope.SelectedChatId);
        }
    };

    $scope.AppendNewMessages = function () {
        AppendNewMessages();
    };

    $scope.checkNewMessages = function () {
        console.log($rootScope.NewMessagesChecker);
        if ($rootScope.IsValid($rootScope.NewMessagesChecker)) {
            window.clearInterval($rootScope.NewMessagesChecker);

            $rootScope.NewMessagesChecker = null;
        }

        $rootScope.NewMessagesChecker = window.setInterval(AppendNewMessages, 30000);
    };

    $scope.checkNewMessages();

    $scope.hideMessageTabs = function () {
        $scope.showallchats = false;
        $scope.showchatwindow = false;
    }

    $scope.ShowAllChatsBox = function () {
        $scope.hideMessageTabs();
        $scope.showallchats = true;
    }

    $scope.ShowChatWindowBox = function () {
        $scope.hideMessageTabs();
        $scope.showchatwindow = true;

        if (!$rootScope.IsValid($scope.SelectedChatId) || $scope.SelectedChatId === 0) {
            if ($rootScope.IsValid($scope.MyChatsList) && $scope.MyChatsList.length > 0) {

                $scope.SelectedChatId = $scope.MyChatsList[0].ChatRoomId;
                $scope.SelectedChat = $scope.MyChatsList[0];

                $scope.OpenChat($scope.SelectedChatId);
            }
        }
    }

    $scope.BlockChat = function (ChatRoomId) {
        bootbox.confirm({
            message: "Sure to Block this Conversation?",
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
                        url: '/Chat/PrivateRoomBlockUser?ChatRoomId=' + ChatRoomId,
                        method: 'GET',
                        headers: { 'Content-Type': 'json' },
                        async: true
                    };

                    $rootScope.IsLoading++;

                    $http(options).then(function mySuccess(response) {
                        $rootScope.IsLoading--;
                        if (response.status === 200 && response.data !== null && response.data !== undefined
                            && response.data.status === "Success") {
                            $scope.GetMyChatsList();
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

    $scope.UnBlockChat = function (ChatRoomId) {
        bootbox.confirm({
            message: "Sure to Unblock this Conversation?",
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
                        url: '/Chat/PrivateRoomUnBlockUser?ChatRoomId=' + ChatRoomId,
                        method: 'GET',
                        headers: { 'Content-Type': 'json' },
                        async: true
                    };

                    $rootScope.IsLoading++;

                    $http(options).then(function mySuccess(response) {
                        $rootScope.IsLoading--;
                        if (response.status === 200 && response.data !== null && response.data !== undefined
                            && response.data.status === "Success") {
                            $scope.GetMyChatsList();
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
};