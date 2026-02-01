var LockerController = function ($scope, $rootScope, $http) {

    $scope.Initialize = function () {

        $rootScope.IsLoading = 0;

        $scope.FirstTimeLoad = true;

        $('#DOB').datetimepicker({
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

        $scope.DOBDatePicker = $('#DOB').data("DateTimePicker");


        $scope.LookupCountry = [];
        $scope.LookupState = [];
        $scope.LookupCity = [];
        $scope.InterestedInMen = false;
        $scope.InterestedInWomen = true;
        $scope.SelectedFile;

        $scope.GetProfileDetails();
    };

    $scope.GetProfileDetails = function () {

        $scope.User = {};
        $scope.ProfilePicURL = '/Locker/GetProfilePic';

        var options = {
            url: '/Locker/GetProfileDetails',
            method: 'GET',
            headers: { 'Content-Type': 'json' },
            async: true
        };

        $rootScope.IsLoading++;

        $http(options).then(function mySuccess(response) {
            $rootScope.IsLoading--;
            if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Success") {
                console.log(response.data.UserProfile);
                $scope.User = response.data.UserProfile;
                if ($scope.User.DOB !== null && $scope.User.DOB !== undefined) {
                    $scope.DOBDatePicker.date(moment($scope.User.DOB));
                    $scope.User.DOB = moment($scope.User.DOB).format('L');
                }
                $scope.User.Gender = $scope.User.Gender.toString();
                $scope.SelectedCountry = $scope.User.LookupCountry;
                $scope.SelectedState = $scope.User.LookupState;
                $scope.SelectedCity = $scope.User.LookupCity;

                $scope.GetLookupCountry();

                if ($scope.SelectedCountry !== null && $scope.SelectedCountry !== undefined) {
                    $scope.GetLookupState($scope.SelectedCountry.ID);
                }
                if ($scope.SelectedState !== null && $scope.SelectedState !== undefined) {
                    $scope.GetLookupCity($scope.SelectedState.ID);
                }
            }
            else if (response.status === 200 && response.data !== null && response.data !== undefined
                && response.data.status === "Failure")
            {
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

    $scope.GetLookupCountry = function () {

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
                $scope.LookupCountry = response.data;
                if ($scope.SelectedCountry === null || $scope.SelectedCountry === undefined) {
                    //$scope.SelectedCountry = $scope.LookupCountry[0];
                    //$scope.GetLookupState($scope.SelectedCountry.ID);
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

    $scope.GetLookupState = function (countryId) {

        if (countryId === null || countryId === undefined) {
            return;
        }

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
                $scope.LookupState = response.data;

                var _states = [];

                if ($scope.SelectedState !== null && $scope.SelectedState !== undefined) {
                    _states = $scope.LookupState.filter(function (item) {
                        return item.ID === $scope.SelectedState.ID;
                    });
                }

                if ($scope.SelectedState === null || $scope.SelectedState === undefined
                    || _states.length === 0) {
                    //$scope.SelectedState = $scope.LookupState[0];
                    $scope.GetLookupCity(0);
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

    $scope.GetLookupCity = function (StateId) {

        if (StateId === null || StateId === undefined) {
            return;
        }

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
                $scope.LookupCity = response.data;

                var _cities = [];

                if ($scope.SelectedCity !== null && $scope.SelectedCity !== undefined) {
                    _cities = $scope.LookupCity.filter(function (item) {
                        return item.ID === $scope.SelectedCity.ID;
                    });
                }

                if ($scope.SelectedCity === null || $scope.SelectedCity === undefined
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

    $scope.SaveProfileDetails = function () {

        console.log($scope.User.DOB);

        var userProfile = {
            UserId: $scope.User.UserId,
            FirstName: $scope.User.FirstName,
            LastName: $scope.User.LastName,
            NickName: $scope.User.NickName,
            DOB: $scope.DOBDatePicker.date().format(),
            Gender: parseInt($scope.User.Gender),
            Description: $scope.User.Description
        };

        if ($scope.SelectedCountry !== null && $scope.SelectedCountry !== undefined) {
            userProfile.Country = $scope.SelectedCountry.ID;
        }

        if ($scope.SelectedState !== null && $scope.SelectedState !== undefined) {
            userProfile.State = $scope.SelectedState.ID;
        }

        if ($scope.SelectedCity !== null && $scope.SelectedCity !== undefined) {
            userProfile.City = $scope.SelectedCity.ID;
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

    $scope.ChangeProfilePic = function () {
        $('#ProfilePic').trigger('click');
    };

    $scope.UploadProfilePic = function () {

        var formData = new FormData();
        var element = $('#ProfilePic');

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
                $scope.ProfilePicURL = '/Locker/GetProfilePic?v=' + v;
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
};