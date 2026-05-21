$.validator.addMethod("mustbetrue", function (value, element) {
    return element.checked === true;
});

$.validator.unobtrusive.adapters.addBool("mustbetrue");