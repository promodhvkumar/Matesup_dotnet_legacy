var SearchController = function ($scope, $rootScope, $http, $sce, $routeParams, $location) {

    $scope.Initialize = function () {
        $scope.hideTabs();
        $scope.showUsersBox();

        $scope.SearchUsersList = [];
        $scope.SearchRoomsList = [];

        $scope.UserSearch = {
            SearchTerm: '',
            Gender: "0",
            OnlyOnline: false,
            OnlyVerifiedUsers: false
        };

        $scope.RoomSearch = {
            SearchTerm: '',
            SkipAlreadyOwned: false,
            SkipAlreadyJoined: false
        };
    };

    $scope.hideTabs = function () {
        $scope.showusers = false;
        $scope.showarenas = false;
    };

    $scope.showUsersBox = function () {
        $scope.hideTabs();
        $scope.showusers = true;
        $scope.GetSearchUsersList();
    };

    $scope.showArenasBox = function () {
        $scope.hideTabs();
        $scope.showarenas = true;
        $scope.GetSearchRoomsList();
    };

    $scope.GetSearchUsersList = function () {

        //$rootScope.IsLoading++;

        var searchdata = { search: $scope.UserSearch };

        var options = {
            url: '/Chat/GetUsersList?paging=' + 20,
            method: 'POST',
            data: searchdata,
            datatype: 'json'
        };

        $http(options).then(function mySuccess(response) {

            //$rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                $scope.SearchUsersList = response.data.Users;
            }
            else {
                console.log("Error Occurred");
            }
        }, function errorCallBack(response) {
            //$rootScope.IsLoading--;
            console.log("Error Occurred");
        });
    };

    $scope.GetSearchRoomsList = function () {
        //$rootScope.IsLoading++;

        var searchdata = { search: $scope.RoomSearch };

        var options = {
            url: '/Chat/GetRoomsList?Paging=' + 20,
            method: 'POST',
            data: searchdata,
            datatype: 'json'
            //headers: { 'Content-Type': 'json' }
        };

        $http(options).then(function mySuccess(response) {

            //$rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                $scope.SearchRoomsList = response.data.Rooms;
            }
            else {
                console.log("Error Occurred");
            }
        }, function errorCallBack(response) {
            //$rootScope.IsLoading--;
            console.log("Error Occurred");
        });
    };
};