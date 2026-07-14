$.validator.addMethod('descriptionminlength20',
    function (value, element, params) {

        if (!value || value === '')
            return true;

        return value.length >= 20;
    }
);

$.validator.unobtrusive.adapters.add('descriptionminlength20', '',
    function (options) {

        options.rules['descriptionminlength20'] = true;
        options.messages['descriptionminlength20'] = options.message;
    }
);
