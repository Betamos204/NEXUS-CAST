import SwiftUI
import ReplayKit

struct ContentView: View {
    @State private var broadcastPicker = false

    var body: some View {
        VStack(spacing: 18) {
            Image(systemName: "display.2")
                .font(.system(size: 52))
                .foregroundStyle(.cyan)
            Text("NEXUS CAST")
                .font(.largeTitle.bold())
            Text("iPad Companion")
                .foregroundStyle(.secondary)
            Text("Mở Control Center → Screen Recording → chọn NEXUS CAST Broadcast để bắt đầu chia sẻ màn hình.")
                .multilineTextAlignment(.center)
                .padding(.horizontal)
            BroadcastPicker()
                .frame(width: 64, height: 64)
            Text("Prototype: Broadcast Extension scaffold. USB streaming transport chưa được bật.")
                .font(.footnote)
                .foregroundStyle(.secondary)
                .multilineTextAlignment(.center)
        }
        .padding(24)
    }
}

struct BroadcastPicker: UIViewRepresentable {
    func makeUIView(context: Context) -> RPSystemBroadcastPickerView {
        let picker = RPSystemBroadcastPickerView()
        picker.preferredExtension = "com.betamos204.nexuscast.companion.broadcast"
        picker.showsMicrophoneButton = true
        return picker
    }

    func updateUIView(_ uiView: RPSystemBroadcastPickerView, context: Context) {}
}
