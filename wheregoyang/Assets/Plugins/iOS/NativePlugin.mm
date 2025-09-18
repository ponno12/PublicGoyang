#import <UIKit/UIDevice.h>

char* cStringCopy(const char* string)
{
    if (string == NULL)
        return NULL;
    
    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);
    
    return res;
}

// This takes a char* you get from Unity and converts it to an NSString* to use in your objective c code. You can mix c++ and objective c all in the same file.
static NSString* CreateNSString(const char* string)
{
    if (string != NULL)
        return [NSString stringWithUTF8String:string];
    else
        return [NSString stringWithUTF8String:""];
}

extern "C" char *GetDeviceID()
{
    return cStringCopy([[[[UIDevice currentDevice] identifierForVendor] UUIDString] UTF8String]);
}


extern "C" char *GetContryCode()
{
    return cStringCopy([[[NSLocale currentLocale] objectForKey:NSLocaleCountryCode] UTF8String]);
}

extern "C" char *GetOSVersion()
{
    return cStringCopy([[[UIDevice currentDevice] systemVersion] UTF8String]);
}

extern "C" char *GetReferrerName()
{
    return cStringCopy("organic");
}
