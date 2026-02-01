var MyRoomsController = function ($scope, $rootScope, $http, $sce, $routeParams, $location) {

    $scope.Initialize = function () {

        $rootScope.IsLoading = 0;

        $scope.MyOwnRoomsList = [];
        $scope.MyJoinedRoomsList = [];
        $scope.PublicRoomsList = [];
        $scope.TrendingRoomsList = [];

        $scope.GetMyOwnRoomsList();
        $scope.GetMyJoinedRoomsList();
        $scope.GetPublicRoomsList();
        $scope.GetTrendingRoomsList();
        $scope.showMyArenasBox();
    };

    $scope.GetMyOwnRoomsList = function () {
        var options = {
            url: '/Chat/GetMyOwnChatRooms',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        $rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            $rootScope.IsLoading--;
            if (response.status === 200 && response.data !== undefined && response.data.status === "Success") {
                $scope.MyOwnRoomsList = response.data.MyOwnChatRooms;
            }
            else {
                bootbox.alert("Error Occurred");
            }
        }, function errorCallBack(response) {
            $rootScope.IsLoading--;
            console.log(response);
        });
    };

    $scope.GetMyJoinedRoomsList = function () {
        var options = {
            url: '/Chat/GetMyJoinedChatRooms',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        $rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            $rootScope.IsLoading--;
            if (response.status === 200 && response.data !== undefined && response.data.status === "Success") {
                $scope.MyJoinedRoomsList = response.data.MyJoinedChatRooms;
            }
            else {
                bootbox.alert("Error Occurred");
            }
        }, function errorCallBack(response) {
            $rootScope.IsLoading--;
            console.log(response);
        });
    };

    $scope.GetPublicRoomsList = function () {
        var options = {
            url: '/Chat/GetPublicChatRooms',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        $rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            $rootScope.IsLoading--;
            if (response.status === 200 && response.data !== undefined && response.data.status === "Success") {
                $scope.PublicRoomsList = response.data.PublicChatRooms;
            }
            else {
                bootbox.alert("Error Occurred");
            }
        }, function errorCallBack(response) {
            $rootScope.IsLoading--;
            console.log(response);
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

    $scope.hideTabs = function () {
        $scope.showmyarenas = false;
        $scope.showpublicarenas = false;
        $scope.showtrendingarenas = false;
    }

    $scope.showMyArenasBox = function () {
        $scope.hideTabs();
        $scope.showmyarenas = true;
    }

    $scope.showPublicArenassBox = function () {
        $scope.hideTabs();
        $scope.showpublicarenas = true;
    }

    $scope.showTrendingArenas = function () {
        $scope.hideTabs();
        $scope.showtrendingarenas = true;
    }
};