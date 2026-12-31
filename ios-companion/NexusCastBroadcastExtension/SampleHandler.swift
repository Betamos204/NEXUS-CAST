import ReplayKit
import CoreMedia

final class SampleHandler: RPBroadcastSampleHandler {
    override func broadcastStarted(withSetupInfo setupInfo: [String : NSObject]?) {
        NSLog("[NEXUS CAST] Broadcast started")
    }

    override func broadcastPaused() {
        NSLog("[NEXUS CAST] Broadcast paused")
    }

    override func broadcastResumed() {
        NSLog("[NEXUS CAST] Broadcast resumed")
    }

    override func broadcastFinished() {
        NSLog("[NEXUS CAST] Broadcast finished")
    }

    override func processSampleBuffer(_ sampleBuffer: CMSampleBuffer,
                                     with sampleBufferType: RPSampleBufferType) {
        switch sampleBufferType {
        case .video:
            // TODO: encode video with VideoToolbox and forward framed packets over USB tunnel.
            break
        case .audioApp, .audioMic:
            // TODO: encode AAC and forward with timestamps for A/V synchronization.
            break
        @unknown default:
            break
        }
    }
}
