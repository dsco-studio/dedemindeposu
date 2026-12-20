// Piril Hali: reklam olcumu baslatma (Firebase Analytics + Facebook Core).
// Pod'lar Editor/PHOlcumDependencies.xml ile gelir; yoksa bu dosya bos derlenir.
#import <UIKit/UIKit.h>

#if __has_include(<FirebaseCore/FirebaseCore.h>)
#import <FirebaseCore/FirebaseCore.h>
#define PH_FIREBASE 1
#endif

#if __has_include(<FBSDKCoreKit/FBSDKCoreKit.h>)
// FBSDKCoreKit-Swift.h bu iki cercevenin protokollerini kullanir; once onlar gelmeli
#import <AuthenticationServices/AuthenticationServices.h>
#import <SafariServices/SafariServices.h>
#import <FBSDKCoreKit/FBSDKCoreKit.h>
#if __has_include(<FBSDKCoreKit/FBSDKCoreKit-Swift.h>)
#import <FBSDKCoreKit/FBSDKCoreKit-Swift.h>
#endif
#define PH_FACEBOOK 1
#endif

@interface PHOlcum : NSObject
@end

@implementation PHOlcum
+ (void)load
{
    [[NSNotificationCenter defaultCenter] addObserverForName:UIApplicationDidFinishLaunchingNotification object:nil queue:[NSOperationQueue mainQueue] usingBlock:^(NSNotification *note) {
#ifdef PH_FIREBASE
        if ([FIRApp defaultApp] == nil && [[NSBundle mainBundle] pathForResource:@"GoogleService-Info" ofType:@"plist"] != nil)
            [FIRApp configure];
#endif
#ifdef PH_FACEBOOK
        if ([[NSBundle mainBundle] objectForInfoDictionaryKey:@"FacebookAppID"] != nil)
            [[FBSDKApplicationDelegate sharedInstance] application:[UIApplication sharedApplication] didFinishLaunchingWithOptions:note.userInfo];
#endif
    }];
}
@end
