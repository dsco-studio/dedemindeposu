#import <UIKit/UIKit.h>

// Piril Hali: hafif dokunsal geri bildirim (C# PHHaptics.Play)
extern "C" void co_haptic(int kind)
{
    dispatch_async(dispatch_get_main_queue(), ^{
        if (kind == 2) {
            UINotificationFeedbackGenerator *g = [[UINotificationFeedbackGenerator alloc] init];
            [g notificationOccurred:UINotificationFeedbackTypeSuccess];
        } else if (kind == 3) {
            UINotificationFeedbackGenerator *g = [[UINotificationFeedbackGenerator alloc] init];
            [g notificationOccurred:UINotificationFeedbackTypeError];
        } else {
            UIImpactFeedbackStyle style = (kind == 1) ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleLight;
            UIImpactFeedbackGenerator *g = [[UIImpactFeedbackGenerator alloc] initWithStyle:style];
            [g impactOccurred];
        }
    });
}
