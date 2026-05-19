var signature = $("#signature").jSignature({'UndoButton':true});

      $('#preview').click(function(){
        var data = signature.jSignature('getData', 'image');
        $('#signaturePreview').attr('src', "data:" + data);
      });

      $('#download').click(function(){
        var image = $('#signaturePreview')[0];
        this.href = image.src;
      });