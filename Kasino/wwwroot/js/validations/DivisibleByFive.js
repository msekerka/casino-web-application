$.validator.addMethod('divisiblebyfive',
    function (value, element, params) {

        if (!value || value === '')
            return true;

        return parseInt(value) % 5 === 0;
    }
);

$.validator.unobtrusive.adapters.add('divisiblebyfive', '',
    function (options) {

        options.rules['divisiblebyfive'] = true;
        options.messages['divisiblebyfive'] = options.message;
    }
);
